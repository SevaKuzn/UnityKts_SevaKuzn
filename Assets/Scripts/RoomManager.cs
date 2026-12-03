using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class RoomData
{
    public int roomNumber;
    public string villagerName;
    public bool hasPet;

    public RoomData(int number, string name, bool pet)
    {
        roomNumber = number;
        villagerName = name;
        hasPet = pet;
    }
    public RoomData Clone()
    {
        return new RoomData(roomNumber, villagerName, hasPet);
    }
}

public class RoomManager : MonoBehaviour
{
    public GameObject roomPrefab;
    public Transform gridContainer;
    public TMP_InputField countInput;
    public Button setCountButton;
    public Button resetButton;
    public Button executeMethodsButton;

    public RoomData[] rooms;

    private RoomData[] _initialRoomsBackup;

    private void Start()
    {
        if (setCountButton != null) setCountButton.onClick.AddListener(UpdateRoomCountFromInput);
        if (resetButton != null) resetButton.onClick.AddListener(ResetToInitialState);
        if (executeMethodsButton != null) executeMethodsButton.onClick.AddListener(RunAllTasks);

        if (rooms == null || rooms.Length == 0)
        {
            rooms = new RoomData[]
            {
                new RoomData(3, "Иванов", true),
                new RoomData(5, "Смит", false),
                new RoomData(6, "Петров", true),
                new RoomData(7, "Смит", true),
                new RoomData(12, "Сидоров", false)
            };
        }

        SaveBackup();
        RebuildUI();
    }

    public void SaveBackup()
    {
        _initialRoomsBackup = new RoomData[rooms.Length];
        for (int i = 0; i < rooms.Length; i++)
        {
            _initialRoomsBackup[i] = rooms[i].Clone();
        }
    }

    public void UpdateRoomCountFromInput()
    {
        if (int.TryParse(countInput.text, out int newCount) && newCount >= 0)
        {
            RoomData[] newRooms = new RoomData[newCount];

            for (int i = 0; i < newCount; i++)
            {
                if (i < rooms.Length)
                {
                    newRooms[i] = rooms[i];
                }
                else
                {
                    newRooms[i] = new RoomData(i + 1, "Новый жилец", false);
                }
            }

            rooms = newRooms;
            SaveBackup();
            RebuildUI();
        }
    }

    public void ResetToInitialState()
    {
        if (_initialRoomsBackup == null) return;

        rooms = new RoomData[_initialRoomsBackup.Length];
        for (int i = 0; i < _initialRoomsBackup.Length; i++)
        {
            rooms[i] = _initialRoomsBackup[i].Clone();
        }

        RebuildUI();
        Debug.Log("<color=cyan>Состояние комнат восстановлено к исходному.</color>");
    }
    private void RebuildUI()
    {
        foreach (Transform child in gridContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < rooms.Length; i++)
        {
            GameObject cardObj = Instantiate(roomPrefab, gridContainer);
            Room itemUI = cardObj.GetComponent<Room>();
            if (itemUI != null)
            {
                itemUI.Setup(rooms[i]);
            }
        }
    }

    public void RunAllTasks()
    {
        if (rooms == null || rooms.Length == 0)
        {
            Debug.LogWarning("Массив комнат пуст!");
            return;
        }

        Debug.Log("=== ЗАПУСК ПРОВЕРКИ ===");

        CountvillagersWithPets();

        CountSmiths();
        CountSingleDigitRooms();
        Reversevillagers();
        RemoveRoomsDivisibleByThree();
        SwapLastPetOwnerWithMinRoom();
        RebuildUI();
    }
    private void CountvillagersWithPets()
    {
        int count = 0;
        foreach (var room in rooms)
        {
            if (room.hasPet) count++;
        }
        Debug.Log($"1. Количество жильцов с животными: {count}");
    }
    private void CountSmiths()
    {
        int count = 0;
        foreach (var room in rooms)
        {
            if (room.villagerName != null && room.villagerName.Trim().Equals("Смит", StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }
        Debug.Log($"2. Количество жильцов с именем \"Смит\": {count}");
    }

    private void CountSingleDigitRooms()
    {
        int count = 0;
        foreach (var room in rooms)
        {
            if (Mathf.Abs(room.roomNumber) < 10)
            {
                count++;
            }
        }
        Debug.Log($"3. Количество комнат с однозначными номерами: {count}");
    }

    private void Reversevillagers()
    {
        int left = 0;
        int right = rooms.Length - 1;

        while (left < right)
        {
            string tempName = rooms[left].villagerName;
            bool tempPet = rooms[left].hasPet;

            rooms[left].villagerName = rooms[right].villagerName;
            rooms[left].hasPet = rooms[right].hasPet;

            rooms[right].villagerName = tempName;
            rooms[right].hasPet = tempPet;

            left++;
            right--;
        }

        Debug.Log("4. Жильцы в комнатах переставлены в обратном порядке.");
    }
    private void RemoveRoomsDivisibleByThree()
    {
        List<RoomData> remainingRooms = new List<RoomData>();

        foreach (var room in rooms)
        {
            if (room.roomNumber % 3 != 0)
            {
                remainingRooms.Add(room);
            }
        }

        int removedCount = rooms.Length - remainingRooms.Count;
        rooms = remainingRooms.ToArray();

        Debug.Log($"5. Удалено комнат, кратных 3: {removedCount}. Осталось комнат: {rooms.Length}");
    }

    private void SwapLastPetOwnerWithMinRoom()
    {
        if (rooms.Length < 2)
        {
            Debug.Log("6. Недостаточно комнат для обмена жильцами.");
            return;
        }
        int lastPetIndex = -1;
        for (int i = rooms.Length - 1; i >= 0; i--)
        {
            if (rooms[i].hasPet)
            {
                lastPetIndex = i;
                break;
            }
        }

        if (lastPetIndex == -1)
        {
            Debug.Log("6. Обмен не выполнен: среди оставшихся жильцов нет владельцев животных.");
            return;
        }
        int minRoomIndex = 0;
        for (int i = 1; i < rooms.Length; i++)
        {
            if (rooms[i].roomNumber < rooms[minRoomIndex].roomNumber)
            {
                minRoomIndex = i;
            }
        }
        string tempName = rooms[lastPetIndex].villagerName;
        bool tempPet = rooms[lastPetIndex].hasPet;

        rooms[lastPetIndex].villagerName = rooms[minRoomIndex].villagerName;
        rooms[lastPetIndex].hasPet = rooms[minRoomIndex].hasPet;

        rooms[minRoomIndex].villagerName = tempName;
        rooms[minRoomIndex].hasPet = tempPet;

        Debug.Log($"6. Жилец из комнаты №{rooms[lastPetIndex].roomNumber} поменялся местами с жильцом из самой маленькой комнаты №{rooms[minRoomIndex].roomNumber}.");
    }
}

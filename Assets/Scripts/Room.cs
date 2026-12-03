using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Room : MonoBehaviour
{
    private RoomData _linkedData;
    public void Setup(RoomData data)
    {
        _linkedData = data;  
    }

    private void OnRoomNumberChanged(string value)
    {
        if (int.TryParse(value, out int result))
        {
            _linkedData.roomNumber = result;
        }
    }

    private void OnNameChanged(string value)
    {
        _linkedData.villagerName = value;
    }

    private void OnPetChanged(bool value)
    {
        _linkedData.hasPet = value;
    }
}

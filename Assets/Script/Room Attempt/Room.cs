using System.Collections;
using System.Collections.Generic;
using UnityEngine;
enum RoomType{
        None,
        Monster,
        Event,
        Shop
    }
class Room 
{
    public RoomType roomType;
    public int column;
    public int row;
    public Vector2 position;
    public Room[] nextRooms;
    public bool selected;

    
}

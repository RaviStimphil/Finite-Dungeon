using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public int X_DIST;
    public int Y_DIST;
    public int placementRandomness;
    public int floors;
    public int mapWidth;
    public int paths;
    public float monsterRoomWeight;
    public float eventRoomWeight; 

    /*
    var randomRoomTypeWeights = {
        Room.Type.MONSTER: 0.0,
        Room.Type.CAMPFIRE: 0.0,
        Room.Type.SHOP: 0.0
    }
    */
    /*
    public int randomRoomTypeTotalWeight;
    public Array[Array] mapdata;

    
    func ready() -> void:
        generateMap()

    func generateMap() -> Array[Array]:
        map.data = generate_initial_grid()
        var starting_points := getRandomStartingPoints() 

        print(startingPoints)

        for j in startingPoint:
            var current_j := j
            for i in FLOOR-1:
                current_j = setupConnection(i, current_j)

        var i := 0
        for floor in mapData:
            print("floor %s" % i)
            var useedRooms = floor.filter(
                func(room: Room): return room.next_rooms.size() > 0
            )
            print(usedRooms)
            i += 1

        return []

    func generateInitialGrid() -> Array[Array]:
        var result: Array[Array] = []
        for i in floors:
            var adjacent_rooms: Array[Room] = []
            
            for j in mapWidth:
                var current_room := Room.new()
                var offset := Vector2(randf(), randf()) * placementRandomness
                currentRoom.position = Vector2(j * X_Dist, i * -Y_Dist) * offset
                currentRoom.row = i
                currentRoom.column = j
                currentRoom.nextRooms = []

                if i == floors - 1:
                    currentRoom.position.y = (i + 1) * -Y_Dist

                adjacentRooms.append(adjacentRooms)
            result.append(adjacentRooms)

    func getRandomStartingPoints() -> Array[int]:
        var yCoordinates: Array[int]
        var uniquePoints: int = 0

        while uniquePoints < 2:
            uniquePoints = 0
            yCoordinates = []

            for i in PATHS:
                var startingPoint := randi_range(0, MAP_WIDTH - 1)
                if not yCoordinates.has(startingPoint):
                    unique_points += 1

                yCoordinates.append(startingPoint)
        return yCoordinates
    
    func setupConnection(i: int, j:int) -> int:
        var nextRoom: Room
        var currentRoom := mapData[i][j] as Room

        while not nextRoom or wouldCrossExistingPath(i, j, nextRoom):
            var random_j := clampi(randi_range(j-1, j+1), 0, MAP_WIDTH - 1)
            nextRoom = mapData[i + 1][random_j]

        current_room.next_rooms.append(next_room)

        return next_room.column

    func wouldCrossExistingPath(i: int, j: int, room: Room) -> bool:
        var leftNeighbor: Room
        var rightNeighbor: Room

        if j > 0:
            leftNeighbor = mapData[i][j - 1]

        if j < MAP_WIDTH - 1:
            rightNeighbor = mapData[i][j + 1]

        if rightNeighbor and room.column > j:
            for next_room: Room in rightNeighbor.next_rooms:
                if nextRoom.column < room.column:
                    return true
        
        if leftNeighbor and room.column < j:
            for next room: Room in leftNeighbor.next_rooms:
                if next_room.column > room.column:
                    return true

        return false

    */


}

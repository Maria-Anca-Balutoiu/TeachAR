using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

[Serializable]
public class ItemIds
{
    public string itemId;
    public string audioId;
    public string videoId;
    public List<string> imageIds;
    public List<string> objIds;
    public List<string> mtlIds;
    public List<string> textureInfoIds;
    public List<List<string>> textureIds;
}

[Serializable]
public class ItemCategoryIds
{
    public string itemCategoryId;
    public List<ItemIds> itemIds;
}

[Serializable]
public class DoorIds
{
    public string doorId;
    public string audioId;
    public string videoId;
    public List<string> imageIds;
    public List<string> objIds;
    public List<string> mtlIds;
    public List<string> textureInfoIds;
    public List<List<string>> textureIds;
}

[Serializable]
public class FloorIds
{
    public string floorId;
    public List<string> junctionIds;
    public List<string> wallIds;
    public List<DoorIds> doorIds;
    public List<string> windowIds;
    public List<ItemCategoryIds> itemCategoryIds;
    public List<string> edgeIds;
}

[Serializable]
public class BuildingIds
{
    public string buildingId;
    public List<FloorIds> floorIds;
}

[Serializable]
public class InsertedId
{
    public string insertedId;
}

[Serializable]
public class User
{
    public string _id;
    public string name;
    public string email;
    public string username;
    public string password;
    public string userCategory;
    public List<string> buildings;
    public int score;
    public List<string> badges;
    public List<string> prize;
    public List<string> ongoingQuests;
    public List<string> completedQuests;
    public List<string> failedQuests;
}

[Serializable]
public class Users
{
    public List<User> documents;
}

[Serializable]
public class UserBuilding
{
    public string _id;
    public string userId;
}

[Serializable]
public class UserBuildings
{
    public List<UserBuilding> documents;
}

[Serializable]
public class Building
{
    public string _id;
    public string name;
    public int floors;
}

[Serializable]
public class Buildings
{
    public List<Building> documents;
}

[Serializable]
public class Floors
{
    public List<FloorDB> documents;
}

[Serializable]
public class FloorDB
{
    public string _id;
    public int index;
    public string buildingId;
    public float positionX;
    public float positionY;
    public float positionZ;
    public float rotationX;
    public float rotationY;
    public float rotationZ;
    public float rotationW;
    public float width;
    public float length;
    public int level;
    public float height;
    public int junctions;
    public int walls;
    public int doors;
    public int windows;
    public int items;
    public int edges;
    public string map;
}

[Serializable]
public class Junctions
{
    public List<JunctionDB> documents;
}

[Serializable]
public class JunctionDB
{
    public string _id;
    public int index;
    public string floorId;
    public float positionX;
    public float positionY;
    public float rotationAngle;
    public string isLink;
}

[Serializable]
public class Walls
{
    public List<WallDB> documents;
}

[Serializable]
public class WallDB
{
    public string _id;
    public int index;
    public string floorId;
    public int junctionOne;
    public int junctionTwo;
}

[Serializable]
public class Doors
{
    public List<DoorDB> documents;
}

[Serializable]
public class DoorDB
{
    public string _id;
    public int index;
    public float positionX;
    public float positionY;
    public float rotationAngle;
    public float width;
    public string floor;
    public string title;
    public string description;
    public string audio;
    public int image;
    public string video;
    public int obj;
    public int mtl;
    public int png;
}

[Serializable]
public class Windows
{
    public List<WindowDB> documents;
}

[Serializable]
public class WindowDB
{
    public string _id;
    public int index;
    public float positionX;
    public float positionY;
    public float rotationAngle;
    public float width;
}

[Serializable]
public class Files
{
    public List<FileInfoDB> documents;
}

[Serializable]
public class FileInfoDB
{
    public string _id;
    public int index;
    public string interestPointId;
    public string fileId;
    public int fileType;
}

[Serializable]
public class Textures
{
    public List<TextureDB> documents;
}

[Serializable]
public class TextureDB
{
    public string _id;
    public int index;
    public string interestPointId;
    public int texture;
}

[Serializable]
public class ItemCategories
{
    public List<ItemCategoryDB> documents;
}

[Serializable]
public class ItemCategoryDB
{
    public string _id;
    public int index;
    public string floorId;
    public string itemCategoryName;
    public int spriteId;
    public int items;
}

[Serializable]
public class ItemCategoryInfo
{
    public ItemCategory itemCategory;
    public List<ItemDB> items;
}

[Serializable]
public class Items
{
    public List<ItemDB> documents;
}

[Serializable]
public class ItemDB
{
    public string _id;
    public int index;
    public string itemCategoryId;
    public float positionX;
    public float positionY;
    public float rotationX;
    public float rotationY;
    public float rotationZ;
    public float rotationW;
    public float width;
    public float length;
    public int connectionFloor;
    public string label;
    public int floor;
    public string connectionName;
    public string title;
    public string description;
    public string audio;
    public int image;
    public string video;
    public int obj;
    public int mtl;
    public int png;
}

[Serializable]
public class Edges
{
    public List<EdgeDB> documents;
}

[Serializable]
public class EdgeDB
{
    public string _id;
    public int index;
    public string floorId;
    public float positionOneX;
    public float positionOneY;
    public float positionTwoX;
    public float positionTwoY;
    public string nameOne;
    public string nameTwo;
    public int floorOne;
    public int floorTwo;
}

[Serializable]
public class CloudAnchors
{
    public List<CloudAnchor> documents;
}

[Serializable]
public class CloudAnchor
{
    public string _id;
    public string anchorId;
    public string buildingId;
}

[Serializable]
public class Quest
{
    public string _id;
    public string title;
    public string preview;
    public string description;
    public int students;
    public int deadline;
    public int floor;
    public float positionX;
    public float positionY;
    public int skippable;
    public int score;
    public List<string> badges;
    public List<string> prize;
    public string user;
    public List<string> checkpoints;
}

[Serializable]
public class Quests
{
    public List<Quest> documents;
}

[Serializable]
public class Checkpoint
{
    public string _id;
    public string title;
    public string task;
    public string floor;
    public float positionX;
    public float positionY;
    public int score;
    public string hint;
    public int scoreToSkip;
    public List<string> nextCheckpoints;
    public int experiment;
    public string qr;
    public string image;
    public List<string> questions;
    public int player1;
    public int player2;
    public int player3;
    public int player4;
}

[Serializable]
public class Checkpoints
{
    public List<Checkpoint> documents;
}

[Serializable]
public class Question
{
    public string _id;
    public string question;
    public List<string> options;
    public List<int> answers;
}

[Serializable]
public class Questions
{
    public List<Question> documents;
}

[Serializable]
public class Class
{
    public string _id;
    public string title;
    public List<string> users;
    public List<string> quests;
}

[Serializable]
public class Classes
{
    public List<Class> documents;
}

[Serializable]
public class OngoingQuest
{
    public string _id;
    public string questId;
    public string deadline;
    public string player1;
    public string player2;
    public string player3;
    public string player4;
    public string player1OngoingCheckpoint;
    public string player2OngoingCheckpoint;
    public string player3OngoingCheckpoint;
    public string player4OngoingCheckpoint;
    public List<string> player1CompletedCheckpoint;
    public List<string> player2CompletedCheckpoint;
    public List<string> player3CompletedCheckpoint;
    public List<string> player4CompletedCheckpoint;
    public float player1Score;
    public float player2Score;
    public float player3Score;
    public float player4Score;
}

[Serializable]
public class OngoingQuests
{
    public List<OngoingQuest> documents;
}
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
public class BuildingData
{
    public string _id;
    public string name;
    public int floors;
}

[Serializable]
public class Buildings
{
    public List<BuildingData> documents;
}

[Serializable]
public class Floors
{
    public List<FloorData> documents;
}

[Serializable]
public class FloorData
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
    public List<JunctionData> documents;
}

[Serializable]
public class JunctionData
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
    public List<WallData> documents;
}

[Serializable]
public class WallData
{
    public string _id;
    public int index;
    public string floorId;
    public int junctionOne;
    public int junctionTwo;
}

[Serializable]
public class Windows
{
    public List<WindowData> documents;
}

[Serializable]
public class WindowData
{
    public string _id;
    public int index;
    public float positionX;
    public float positionY;
    public float rotationAngle;
    public float width;
}

[Serializable]
public class Doors
{
    public List<DoorData> documents;
}

[Serializable]
public class DoorData
{
    public string _id;
    public int index;
    public float positionX;
    public float positionY;
    public float rotationAngle;
    public float width;
    public int floor;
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
public class ItemCategories
{
    public List<ItemCategoryData> documents;
}

[Serializable]
public class ItemCategoryData
{
    public string _id;
    public int index;
    public string floorId;
    public string itemCategoryName;
    public int spriteId;
    public int items;
}

[Serializable]
public class Items
{
    public List<ItemData> documents;
}

[Serializable]
public class ItemData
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
    public List<EdgeData> documents;
}

[Serializable]
public class EdgeData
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
    public string buildingId;
    public string floorId;
    public string anchorId;
    public float positionX;
    public float positionY;
    public float positionZ;
    public float rotationX;
    public float rotationY;
    public float rotationZ;
    public float rotationW;
    public float initialPositionX;
    public float initialPositionY;
    public float initialPositionZ;
    public float initialRotationX;
    public float initialRotationY;
    public float initialRotationZ;
    public float initialRotationW;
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
public class GridFSResponse
{
    public Document document; // Assuming your response has a 'document' field

    [Serializable]
    public class Document
    {
        public string _id; // ObjectId as string
        public int length;
        public int chunkSize;
        public string uploadDate;
        public string md5;
        public string filename;
    }
}

// Classes to match the new JSON structure
public class MongoChunkData
{
    public string Data { get; set; }  // Base64-encoded data
    public int Subtype { get; set; }  // Binary subtype (not relevant here)
}

public class MongoChunkDocument
{
    public string _id { get; set; }  // ObjectId of the chunk
    public string files_id { get; set; }  // ObjectId of the parent file
    public int n { get; set; }  // Chunk number
    public MongoChunkData data { get; set; }  // Data containing the base64 part
}

public class MongoChunkResponse
{
    public MongoChunkDocument document { get; set; }  // The main document
}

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
    public float player1TotalScore;
    public float player2TotalScore;
    public float player3TotalScore;
    public float player4TotalScore;
}

[Serializable]
public class OngoingQuests
{
    public List<OngoingQuest> documents;
}

[Serializable]
public class Classmate
{
    public string name;
    public string id;
}

[Serializable]
public class Request
{
    public string _id;
    public string questId;
    public string player1;
    public string player2;
    public string player3;
    public string player4;
    public int status2;
    public int status3;
    public int status4;
}

[Serializable]
public class Requests
{
    public List<Request> documents;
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

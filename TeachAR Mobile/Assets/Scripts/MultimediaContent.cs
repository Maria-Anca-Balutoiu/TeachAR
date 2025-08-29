using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using System.IO;
using Dummiesman;
using static Building;

public class MultimediaContent : MonoBehaviour
{
    public GameObject infoPointMenu;
    public static MultimediaContent Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    public void EnableInfoPoint(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        InfoPointSetTitle(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door);
        InfoPointSetDescription(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door);
        StartCoroutine(InfoPointSetAudio(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex,  door));
        InfoPointSetImages(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door);
        StartCoroutine(InfoPointSetVideo(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door));
        //InfoPointSet3DModel(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door);
    }

    public void InfoPointSetTitle(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        if (door == true)
        {
            if (Building.Instance.floors[count].doors[doorIndex].content.title != null && Building.Instance.floors[count].doors[doorIndex].content.title != "")
            {
                infoPoint.transform.GetChild(0).gameObject.SetActive(true);
                infoPoint.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TMP_Text>().text = Building.Instance.floors[count].doors[doorIndex].content.title;
            }
        }
        else
        {
            if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.title != null && Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.title != "")
            {
            infoPoint.transform.GetChild(0).gameObject.SetActive(true);
            infoPoint.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TMP_Text>().text = Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.title;
            }
        }
    }

    public void InfoPointSetDescription(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        if (door == true)
        {
            if (Building.Instance.floors[count].doors[doorIndex].content.description != null && Building.Instance.floors[count].doors[doorIndex].content.description != "")
            {
                infoPoint.transform.GetChild(1).gameObject.SetActive(true);
                infoPoint.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).gameObject.GetComponent<TMP_Text>().text = Building.Instance.floors[count].doors[doorIndex].content.description;
            }
        }
        else
        {
            if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.description != null && Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.description != "")
            {
                infoPoint.transform.GetChild(1).gameObject.SetActive(true);
                infoPoint.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetChild(0).gameObject.GetComponent<TMP_Text>().text = Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.description;
            }
        }
    }

    public IEnumerator InfoPointSetAudio(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        if (door == true)
        {
            if (Building.Instance.floors[count].doors[doorIndex].content.audio != null && Building.Instance.floors[count].doors[doorIndex].content.audio != "")
            {
                infoPoint.transform.GetChild(5).gameObject.SetActive(true);

                infoPoint.transform.GetChild(5).GetChild(0).gameObject.SetActive(true);
                infoPoint.transform.GetChild(5).GetChild(0).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(5).GetChild(0).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    PlayAudio(infoPoint.transform.GetChild(5).GetChild(0).gameObject, infoPoint.transform.GetChild(5).GetChild(1).gameObject,
                        infoPoint.transform.GetChild(5).GetChild(2).gameObject.GetComponent<AudioSource>(), count, itemCatedoryIndex, itemIndex,
                        doorIndex, door);
                });

                infoPoint.transform.GetChild(5).GetChild(1).gameObject.SetActive(false);
                infoPoint.transform.GetChild(5).GetChild(1).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(5).GetChild(1).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    StopAudio(infoPoint.transform.GetChild(5).GetChild(0).gameObject, infoPoint.transform.GetChild(5).GetChild(1).gameObject,
                        infoPoint.transform.GetChild(5).GetChild(2).gameObject.GetComponent<AudioSource>());
                });

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].doors[doorIndex].content.audio, Building.Instance.floors[count].doors[doorIndex].content.audio));
                byte[] byteArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/audio_" + Building.Instance.floors[count].doors[doorIndex].content.audio);
                yield return StartCoroutine(LoadAudioClipFromMP3Data(byteArray, infoPoint.transform.GetChild(5).GetChild(2).gameObject.GetComponent<AudioSource>()));
            }
        }
        else
        {
            if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.audio != null && Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.audio != "")
            {
                infoPoint.transform.GetChild(5).gameObject.SetActive(true);

                infoPoint.transform.GetChild(5).GetChild(0).gameObject.SetActive(true);
                infoPoint.transform.GetChild(5).GetChild(0).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(5).GetChild(0).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    PlayAudio(infoPoint.transform.GetChild(5).GetChild(0).gameObject, infoPoint.transform.GetChild(5).GetChild(1).gameObject,
                        infoPoint.transform.GetChild(5).GetChild(2).gameObject.GetComponent<AudioSource>(), count, itemCatedoryIndex, itemIndex,
                        doorIndex, door);
                });

                infoPoint.transform.GetChild(5).GetChild(1).gameObject.SetActive(false);
                infoPoint.transform.GetChild(5).GetChild(1).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(5).GetChild(1).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    StopAudio(infoPoint.transform.GetChild(5).GetChild(0).gameObject, infoPoint.transform.GetChild(5).GetChild(1).gameObject,
                        infoPoint.transform.GetChild(5).GetChild(2).gameObject.GetComponent<AudioSource>());
                });

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.audio, Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.audio));
                byte[] byteArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/audio_" + Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.audio);
                yield return StartCoroutine(LoadAudioClipFromMP3Data(byteArray, infoPoint.transform.GetChild(5).GetChild(2).gameObject.GetComponent<AudioSource>()));
            }
        }
    }

    public void InfoPointSetImages(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        if ((door == true && Building.Instance.floors[count].doors[doorIndex].content.images.Count > 0) ||
            (door == false && Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.images.Count > 0))
        {
            infoPoint.transform.GetChild(2).gameObject.SetActive(true);

            infoPoint.transform.GetChild(2).GetChild(0).GetChild(1).gameObject.SetActive(true);
            SelectImage(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, 0);

            infoPoint.transform.GetChild(2).GetChild(0).GetChild(0).gameObject.SetActive(true);
            infoPoint.transform.GetChild(2).GetChild(0).GetChild(0).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
            infoPoint.transform.GetChild(2).GetChild(0).GetChild(0).gameObject.GetComponent<Button>().onClick.AddListener(delegate { SelectImage(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, -1); });

            infoPoint.transform.GetChild(2).GetChild(0).GetChild(2).gameObject.SetActive(true);
            infoPoint.transform.GetChild(2).GetChild(0).GetChild(2).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
            infoPoint.transform.GetChild(2).GetChild(0).GetChild(2).gameObject.GetComponent<Button>().onClick.AddListener(delegate { SelectImage(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, 1); });
        }
    }

    public IEnumerator InfoPointSetVideo(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        if (door == true)
        {
            if (Building.Instance.floors[count].doors[doorIndex].content.video != null && Building.Instance.floors[count].doors[doorIndex].content.video != "")
            {
                infoPoint.transform.GetChild(3).gameObject.SetActive(true);

                infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    PlayVideo(infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(0).gameObject.GetComponent<VideoPlayer>(),
                        count, itemCatedoryIndex, itemIndex, doorIndex, door);
                });

                infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    StopVideo(infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(0).gameObject.GetComponent<VideoPlayer>());
                });

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].doors[doorIndex].content.video, Building.Instance.floors[count].doors[doorIndex].content.video));
                byte[] byteArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/video_" + Building.Instance.floors[count].doors[doorIndex].content.video);
                yield return StartCoroutine(LoadVideoClipFromMP3Data(byteArray, infoPoint.transform.GetChild(3).GetChild(0).GetChild(0).gameObject.GetComponent<VideoPlayer>(),
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(1).gameObject));
                infoPoint.transform.GetChild(3).GetChild(0).GetChild(1).gameObject.SetActive(true);
            }
        }
        else
        {
            if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.video != null && Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.video != "")
            {
                infoPoint.transform.GetChild(3).gameObject.SetActive(true);

                infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    PlayVideo(infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(0).gameObject.GetComponent<VideoPlayer>(),
                        count, itemCatedoryIndex, itemIndex, doorIndex, door);
                });

                infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject.GetComponent<Button>().onClick.AddListener(delegate
                {
                    StopVideo(infoPoint.transform.GetChild(3).GetChild(0).GetChild(2).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(3).gameObject,
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(0).gameObject.GetComponent<VideoPlayer>());
                });

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.video, Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.video));
                byte[] byteArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/video_" + Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.video);
                yield return StartCoroutine(LoadVideoClipFromMP3Data(byteArray, infoPoint.transform.GetChild(3).GetChild(0).GetChild(0).gameObject.GetComponent<VideoPlayer>(),
                        infoPoint.transform.GetChild(3).GetChild(0).GetChild(1).gameObject));
                infoPoint.transform.GetChild(3).GetChild(0).GetChild(1).gameObject.SetActive(true);
            }
        }
    }

    public void InfoPointSet3DModel(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        if ((door == true && Building.Instance.floors[count].doors[doorIndex].content.models.Count > 0) ||
            (door == false && Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.models.Count > 0))
        {
            infoPoint.transform.GetChild(4).gameObject.SetActive(true);

            infoPoint.transform.GetChild(4).GetChild(1).gameObject.SetActive(true);
            StartCoroutine(Select3DModel(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, 0));

            infoPoint.transform.GetChild(4).GetChild(0).GetChild(0).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
            infoPoint.transform.GetChild(4).GetChild(0).GetChild(0).gameObject.GetComponent<Button>().onClick.AddListener(delegate { StartCoroutine(Select3DModel(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, -1)); });

            infoPoint.transform.GetChild(4).GetChild(0).GetChild(1).gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
            infoPoint.transform.GetChild(4).GetChild(0).GetChild(1).gameObject.GetComponent<Button>().onClick.AddListener(delegate { StartCoroutine(Select3DModel(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, 1)); });
        }
    }

    public void SelectImage(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door, int step)
    {
        if (door == true)
        {
            if (Building.Instance.floors[count].doors[doorIndex].content.images.Count > 0)
            {
                Building.Instance.floors[count].doors[doorIndex].content.currentImage += step;

                if (Building.Instance.floors[count].doors[doorIndex].content.currentImage == Building.Instance.floors[count].doors[doorIndex].content.images.Count)
                {
                    Building.Instance.floors[count].doors[doorIndex].content.currentImage = 0;
                }
                else
                {
                    if (Building.Instance.floors[count].doors[doorIndex].content.currentImage < 0)
                    {
                        Building.Instance.floors[count].doors[doorIndex].content.currentImage = Building.Instance.floors[count].doors[doorIndex].content.images.Count - 1;
                    }
                }

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].doors[doorIndex].content.images[Building.Instance.floors[count].doors[doorIndex].content.currentImage],
                //    Building.Instance.floors[count].doors[doorIndex].content.images[Building.Instance.floors[count].doors[doorIndex].content.currentImage]));

                Texture2D texture = http.Instance.LoadTextureFromFile(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].doors[doorIndex].content.images[Building.Instance.floors[count].doors[doorIndex].content.currentImage]);
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(texture.width / 2, texture.height / 2));
                Image image = infoPoint.transform.GetChild(2).GetChild(0).GetChild(1).gameObject.GetComponent<Image>();
                image.GetComponent<Image>().overrideSprite = sprite;
            }
        }
        else
        {
            if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.images.Count > 0)
            {
                Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage += step;

                if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage == Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.images.Count)
                {
                    Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage = 0;
                }
                else
                {
                    if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage < 0)
                    {
                        Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage = Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.images.Count - 1;
                    }
                }

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.images[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage],
                //    Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.images[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage]));

                Texture2D texture = http.Instance.LoadTextureFromFile(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.images[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.currentImage]);
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(texture.width / 2, texture.height / 2));
                Image image = infoPoint.transform.GetChild(2).GetChild(0).GetChild(1).gameObject.GetComponent<Image>();
                image.GetComponent<Image>().overrideSprite = sprite;
            }
        }
    }

    public void PlayAudio(GameObject play, GameObject stop, AudioSource audio, int index, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        bool playable = false;

        if (door == true && Building.Instance.floors[index].doors[doorIndex].content.audio != "")
        {
            playable = true;
        }
        else
        {
            if (door == false && Building.Instance.floors[index].itemCategories[itemCatedoryIndex].items[itemIndex].content.audio != "")
            {
                playable = true;
            }
        }

        if (playable == true)
        {
            play.SetActive(false);
            stop.SetActive(true);
            audio.Play();
            StartCoroutine(ResetAudioButtons(play, stop, audio));
        }
    }

    public void StopAudio(GameObject play, GameObject stop, AudioSource audio)
    {
        play.SetActive(true);
        stop.SetActive(false);
        audio.Stop();
    }

    public IEnumerator ResetAudioButtons(GameObject play, GameObject stop, AudioSource audio)
    {
        while (audio.isPlaying)
        {
            yield return null;
        }

        play.SetActive(true);
        stop.SetActive(false);
    }

    IEnumerator LoadAudioClipFromMP3Data(byte[] mp3Data, AudioSource audioSource)
    {
        // Convert byte[] to a temporary file URL
        string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, "tempAudio.mp3");
        System.IO.File.WriteAllBytes(tempFilePath, mp3Data);
        string fileUrl = "file://" + tempFilePath;

        // Load the AudioClip using UnityWebRequest
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(fileUrl, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to load AudioClip: " + www.error);
            }
            else
            {
                AudioClip audioClip = DownloadHandlerAudioClip.GetContent(www);

                // Play the loaded AudioClip
                audioSource.clip = audioClip;
            }
        }

        // Optionally delete the temporary file after loading
        //System.IO.File.Delete(tempFilePath);
    }

    public void PlayVideo(GameObject play, GameObject stop, VideoPlayer video, int index, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door)
    {
        if (door == true)
        {
            if (Building.Instance.floors[index].doors[doorIndex].content.video != "")
            {
                play.SetActive(false);
                stop.SetActive(true);
                video.gameObject.SetActive(true);
                video.Play();
                StartCoroutine(ResetVideoButtons(play, stop, video));
            }
        }
        else
        {
            if (Building.Instance.floors[index].itemCategories[itemCatedoryIndex].items[itemIndex].content.video != "")
            {
                play.SetActive(false);
                stop.SetActive(true);
                video.gameObject.SetActive(true);
                video.Play();
                StartCoroutine(ResetVideoButtons(play, stop, video));
            }
        }
    }

    public void StopVideo(GameObject play, GameObject stop, VideoPlayer video)
    {
        play.SetActive(true);
        stop.SetActive(false);
        video.Stop();
    }

    public IEnumerator ResetVideoButtons(GameObject play, GameObject stop, VideoPlayer video)
    {
        yield return new WaitForSeconds(0.1f);

        while (video.isPlaying)
        {
            yield return null;
        }

        play.SetActive(true);
        stop.SetActive(false);
    }

    IEnumerator LoadVideoClipFromMP3Data(byte[] videoData, VideoPlayer videoPlayer, GameObject projection)
    {
        // Convert byte[] to a temporary file URL
        string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, "tempVideo.mp4");
        System.IO.File.WriteAllBytes(tempFilePath, videoData);
        string fileUrl = "file://" + tempFilePath;

        // Set up the VideoPlayer to use the temporary file
        videoPlayer.gameObject.SetActive(true);
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = fileUrl;

        // Prepare the VideoPlayer
        videoPlayer.Prepare();

        // Wait until the video is fully prepared
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        // Debug logs to check video properties
        Debug.Log($"Video Length: {videoPlayer.length} seconds");
        Debug.Log($"Video Frame Count: {videoPlayer.frameCount}");
        Debug.Log($"Video Frame Rate: {videoPlayer.frameRate}");

        // Activate the projection object if needed
        projection.SetActive(true);

        // Subscribe to VideoPlayer events
        videoPlayer.loopPointReached += OnVideoEnd;

        // Play the video
        //videoPlayer.Play();

        // Monitor playback to ensure the video continues playing
        while (videoPlayer.isPlaying)
        {
            Debug.Log($"Playing video at time: {videoPlayer.time}");
            yield return null; // Continue while video is playing
        }

        Debug.Log("Video has finished playing.");

        // Clean up the temporary file after playback
        try
        {
            if (System.IO.File.Exists(tempFilePath))
            {
                //System.IO.File.Delete(tempFilePath);
            }
        }
        catch (System.IO.IOException ioEx)
        {
            Debug.LogError("Failed to delete temporary file: " + ioEx.Message);
        }
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video has reached the end.");
        // Additional logic to handle the end of the video
    }

    public IEnumerator Select3DModel(GameObject infoPoint, int count, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door, int step)
    {
        if (door == true)
        {
            if (Building.Instance.floors[count].doors[doorIndex].content.models.Count > 0)
            {
                Building.Instance.floors[count].doors[doorIndex].content.current3DModel += step;

                if (Building.Instance.floors[count].doors[doorIndex].content.current3DModel == Building.Instance.floors[count].doors[doorIndex].content.models.Count)
                {
                    Building.Instance.floors[count].doors[doorIndex].content.current3DModel = 0;
                }
                else
                {
                    if (Building.Instance.floors[count].doors[doorIndex].content.current3DModel < 0)
                    {
                        Building.Instance.floors[count].doors[doorIndex].content.current3DModel = Building.Instance.floors[count].doors[doorIndex].content.models.Count - 1;
                    }
                }

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].doors[doorIndex].content.models[Building.Instance.floors[count].doors[doorIndex].content.current3DModel],
                //    Building.Instance.floors[count].doors[doorIndex].content.models[Building.Instance.floors[count].doors[doorIndex].content.current3DModel]));

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].doors[doorIndex].content.mtls[Building.Instance.floors[count].doors[doorIndex].content.current3DModel],
                //    Building.Instance.floors[count].doors[doorIndex].content.mtls[Building.Instance.floors[count].doors[doorIndex].content.current3DModel]));

                List<byte[]> pngArray = new List<byte[]>();
                List<string> pngNames = new List<string>();

                for (int i = 0; i < Building.Instance.floors[count].doors[doorIndex].content.pngs[Building.Instance.floors[count].doors[doorIndex].content.current3DModel].Count; i++)
                {
                    //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].doors[doorIndex].content.pngs[Building.Instance.floors[count].doors[doorIndex].content.current3DModel][i],
                    //    Building.Instance.floors[count].doors[doorIndex].content.pngs[Building.Instance.floors[count].doors[doorIndex].content.current3DModel][i]));
                    pngArray.Add(File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].doors[doorIndex].content.pngs[Building.Instance.floors[count].doors[doorIndex].content.current3DModel][i]));
                    yield return StartCoroutine(http.Instance.GetFilename(Building.Instance.floors[count].doors[doorIndex].content.pngs[Building.Instance.floors[count].doors[doorIndex].content.current3DModel][i],
                        Building.Instance.floors[count].doors[doorIndex].content.pngs[Building.Instance.floors[count].doors[doorIndex].content.current3DModel][i], pngNames));
                }

                byte[] mtlArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].doors[doorIndex].content.mtls[Building.Instance.floors[count].doors[doorIndex].content.current3DModel]);
                byte[] objArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].doors[doorIndex].content.models[Building.Instance.floors[count].doors[doorIndex].content.current3DModel]);
                Load3DModelFromData(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, mtlArray, objArray, pngArray, pngNames);
            }
        }
        else
        {
            if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.models.Count > 0)
            {
                Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel += step;

                if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel == Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.models.Count)
                {
                    Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel = 0;
                }
                else
                {
                    if (Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel < 0)
                    {
                        Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel = Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.models.Count - 1;
                    }
                }

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.models[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel],
                //    Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.models[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel]));

                //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.mtls[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel],
                //    Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.mtls[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel]));

                List<byte[]> pngArray = new List<byte[]>();
                List<string> pngNames = new List<string>();

                for (int i = 0; i < Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.pngs[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel].Count; i++)
                {
                    //yield return StartCoroutine(http.Instance.DownloadFile(Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.pngs[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel][i],
                    //    Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.pngs[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel][i]));
                    pngArray.Add(File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.pngs[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel][i]));
                    yield return StartCoroutine(http.Instance.GetFilename(Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.pngs[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel][i],
                        Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.pngs[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel][i], pngNames));
                }

                byte[] mtlArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.mtls[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel]);
                byte[] objArray = File.ReadAllBytes(Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "/" + Building.Instance.floors[count]._id + "/image_" + Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.models[Building.Instance.floors[count].itemCategories[itemCatedoryIndex].items[itemIndex].content.current3DModel]);
                Load3DModelFromData(infoPoint, count, itemCatedoryIndex, itemIndex, doorIndex, door, mtlArray, objArray, pngArray, pngNames);
            }
        }
    }

    public void Load3DModelFromData(GameObject infoPoint, int index, int itemCatedoryIndex, int itemIndex, int doorIndex, bool door, byte[] mtlData, byte[] objData, List<byte[]> pngData, List<string> pngNames)
    {
        Destroy(infoPoint.transform.GetChild(4).GetChild(1).GetChild(0).gameObject);

        for (int i = 0; i < pngData.Count; i++)
        {
            string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, pngNames[i]);
            System.IO.File.WriteAllBytes(tempFilePath, pngData[i]);
        }

        GameObject loadedObject = new GameObject();

        if (door == true)
        {
            if (Building.Instance.floors[index].doors[doorIndex].content.mtls[Building.Instance.floors[index].doors[doorIndex].content.mtls.Count - 1] != "")
            {
                loadedObject = new OBJLoader().Load(new MemoryStream(objData), new MemoryStream(mtlData), Application.temporaryCachePath);
            }
            else
            {
                loadedObject = new OBJLoader().Load(new MemoryStream(objData), Application.temporaryCachePath);
            }
        }
        else
        {
            if (Building.Instance.floors[index].itemCategories[itemCatedoryIndex].items[itemIndex].content.mtls[Building.Instance.floors[index].itemCategories[itemCatedoryIndex].items[itemIndex].content.mtls.Count - 1] != "")
            {
                loadedObject = new OBJLoader().Load(new MemoryStream(objData), new MemoryStream(mtlData), Application.temporaryCachePath);
            }
            else
            {
                loadedObject = new OBJLoader().Load(new MemoryStream(objData), Application.temporaryCachePath);
            }
        }

        if (loadedObject.transform.childCount > 0)
        {
            foreach (Transform child in loadedObject.transform)
            {
                ScaleToFit(infoPoint, child);
            }
        }

        loadedObject.transform.SetParent(infoPoint.transform.GetChild(4).GetChild(1));
        loadedObject.transform.localScale = new Vector3(-1, 1, 1);
        loadedObject.transform.localPosition = new Vector3(0, 0, 0);
        //Debug.Log(loadedObject.transform.GetChild(0).localScale);
        for (int i = 0; i < pngData.Count; i++)
        {
            string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, pngNames[i]);
            //System.IO.File.Delete(tempFilePath);
        }
    }

    void ScaleToFit(GameObject infoPoint, Transform child)
    {
        // get the size of the child object
        if (child.GetComponent<Renderer>())
        {
            Vector3 childSize = child.GetComponent<Renderer>().bounds.size;

            // get the size of the container
            Vector3 containerSize = new Vector3(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform.localScale.x * infoPoint.transform.GetChild(4).GetChild(1).transform.localScale.x * infoPoint.transform.GetChild(4).transform.localScale.x * infoPoint.transform.localScale.x,
                                                CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform.localScale.y * infoPoint.transform.GetChild(4).GetChild(1).transform.localScale.y * infoPoint.transform.GetChild(4).transform.localScale.y * infoPoint.transform.localScale.y,
                                                CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform.localScale.z * infoPoint.transform.GetChild(4).GetChild(1).transform.localScale.z * infoPoint.transform.GetChild(4).transform.localScale.z * infoPoint.transform.localScale.z);
            //Debug.Log(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform.position);
            //Debug.Log(containerSize);
            // if the child object is larger than the container, scale it down
            if (childSize.x > containerSize.x || childSize.y > containerSize.y || childSize.z > containerSize.z)
            {
                // scale the child object down to fit within the container
                child.localScale = new Vector3(
                    Mathf.Min(childSize.x / containerSize.x, containerSize.x / 20),
                    Mathf.Min(childSize.y / containerSize.y, containerSize.x / 20),
                    Mathf.Min(childSize.z / containerSize.z, containerSize.x / 20)
                );
            }
        }
    }
}

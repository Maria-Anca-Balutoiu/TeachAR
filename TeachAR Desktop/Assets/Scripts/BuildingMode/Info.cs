using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Info
{
    public string title;
    public string description;
    public string audio;
    public List<string> images;
    public string video;
    public List<string> obj;
    public List<string> mtl;
    public List<string> pngInfo;
    public List<List<string>> png;
    public List<string> imageIds;
    public List<string> objIds;
    public List<string> mtlIds;
    public List<string> pngInfoIds;
    public List<List<string>> pngIds;

    public Info(string title, string description, string audio, List<string> images, string video, List<string> obj, List<string> mtl, List<string> pngInfo, List<List<string>> png)
    {
        this.title = title;
        this.description = description;
        this.audio = audio;
        this.images = new List<string>(images.Count);
        this.video = video;
        this.obj = new List<string>(obj.Count);
        this.mtl = new List<string>(mtl.Count);
        this.png = new List<List<string>>(png.Count);

        this.pngInfo = new List<string>(pngInfo.Count);
        this.pngInfoIds = new List<string>(pngInfo.Count);

        pngInfo.ForEach((item) =>
        {
            this.pngInfo.Add(new string(item));
            this.pngInfoIds.Add(new string(item));
        });

        this.imageIds = new List<string>(images.Count);

        images.ForEach((item) =>
        {
            this.images.Add(new string(item));
            this.imageIds.Add(new string(item));
        });

        this.objIds = new List<string>(obj.Count);

        obj.ForEach((item) =>
        {
            this.obj.Add(new string(item));
            this.objIds.Add(new string(item));
        });

        this.mtlIds = new List<string>(mtl.Count);

        mtl.ForEach((item) =>
        {
            this.mtl.Add(new string(item));
            this.mtlIds.Add(new string(item));
        });

        this.pngIds = new List<List<string>>(png.Count);

        png.ForEach((item) =>
        {
            List<string> ids = new List<string>(item.Count);

            item.ForEach((item) =>
            {
                ids.Add(new string(item));
            });

            this.png.Add(new List<string>(ids));
            this.pngIds.Add(new List<string>(ids));
        });
    }
}

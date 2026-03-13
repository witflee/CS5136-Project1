using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System;
using TMPro;

public class WeatherAPI : MonoBehaviour
{
    // frankenmuth
    public GameObject fmWeatherTextObject;
    public GameObject fmTimeTextObject;

    // las vegas
    public GameObject lvWeatherTextObject;
    public GameObject lvTimeTextObject;

    // weather icons
    public Material fmIconMaterial;
    public Material lvIconMaterial;

    public RawImage fmIconObject;
    public RawImage lvIconObject;

    // public SpriteRenderer fmIconObject;
    // public SpriteRenderer lvIconObject;
    
    // add your personal API key after APPID= and before &units=
    // frankenmuth lat & long
    string urlFM = "https://api.openweathermap.org/data/2.5/weather?lat=43.3317&lon=83.7380&APPID=c2caf301ce4d806b4e8977264e9add74&units=imperial";

    // vegas lat & long
    string urlLV = "https://api.openweathermap.org/data/2.5/weather?lat=36.1716&lon=115.1391&APPID=c2caf301ce4d806b4e8977264e9add74&units=imperial";


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hello");

        // wait a couple seconds to start and then refresh every 900 seconds

       InvokeRepeating("GetDataFromWeb", 2f, 900f);
    }

    void GetDataFromWeb()
    {
        StartCoroutine(GetRequest(urlFM));
        StartCoroutine(GetRequest(urlLV));
    }

    public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
    {
        // Unix timestamp is seconds past epoch
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
        return dateTime;
    }


    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();


            if (webRequest.result ==  UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(": Error: " + webRequest.error);
            }
            else
            {
                // print out the weather data to make sure it makes sense
                Debug.Log(":\nReceived: " + webRequest.downloadHandler.text);

                // this code will NOT fail gracefully, so make sure you have
                // your API key before running or you will get an error

            	// grab the current temperature and simplify it if needed
            	int startTemp = webRequest.downloadHandler.text.IndexOf("temp",0);
            	int endTemp = webRequest.downloadHandler.text.IndexOf(",",startTemp);
				double tempF = float.Parse(webRequest.downloadHandler.text.Substring(startTemp+6, (endTemp-startTemp-6)));
				int easyTempF = Mathf.RoundToInt((float)tempF);
                Debug.Log ("integer temperature is " + easyTempF.ToString());

                int startConditions = webRequest.downloadHandler.text.IndexOf("main",0);
                int endConditions = webRequest.downloadHandler.text.IndexOf(",",startConditions);
                string conditions = webRequest.downloadHandler.text.Substring(startConditions+7, (endConditions-startConditions-8));
                Debug.Log("conditions: " + conditions);

                int startIcon = webRequest.downloadHandler.text.IndexOf("icon",0);
                int endIcon = webRequest.downloadHandler.text.IndexOf("}",startIcon);
                string icon = webRequest.downloadHandler.text.Substring(startIcon+7, (endIcon-startIcon-8));
                Debug.Log("icon id = " + icon);

                int startTime = webRequest.downloadHandler.text.IndexOf("dt",0);
                int endTime = webRequest.downloadHandler.text.IndexOf(",",startTime);
                double time = float.Parse(webRequest.downloadHandler.text.Substring(startTime+4, (endTime-startTime-4)));
                string timeString = UnixTimeStampToDateTime(time).ToString();
                Debug.Log("time: " + timeString);

                int startLat = webRequest.downloadHandler.text.IndexOf("lat",0);
                int endLat = webRequest.downloadHandler.text.IndexOf(",",startLat);
                string lat = webRequest.downloadHandler.text.Substring(startLat+5, (endLat-startLat-6));
                Debug.Log("lat " + lat);

                if(lat == "43.3317") {
                    fmWeatherTextObject.GetComponent<TextMeshPro>().text = "" + easyTempF.ToString() + "°F\n" + conditions;
                    fmTimeTextObject.GetComponent<TextMeshPro>().text = "" + timeString;
                    StartCoroutine(DownloadImageFromURL("https://openweathermap.org/payload/api/media/file/" + icon + "%402x.png", lat));
                } else if (lat == "36.1716") {
                    lvWeatherTextObject.GetComponent<TextMeshPro>().text = "" + easyTempF.ToString() + "°F\n" + conditions;
                    lvTimeTextObject.GetComponent<TextMeshPro>().text = "" + timeString;
                    StartCoroutine(DownloadImageFromURL("https://openweathermap.org/payload/api/media/file/" + icon + "%402x.png", lat));
                } else {
                    Debug.Log("Error: latitude does not match either location");
                }
            }
        }
    }

    IEnumerator DownloadImageFromURL(string uri, string lat)
    {
        using (UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(": Error: " + webRequest.error);
            }
            else
            {
                Debug.Log(":\nReceived: " + webRequest.downloadHandler.text);
                Texture2D downloadedTexture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;

                // fmIconObject.GetComponent<Renderer>().material.mainTexture = downloadedTexture;
                // lvIconObject.GetComponent<Renderer>().material.mainTexture = downloadedTexture;

                if(lat == "43.3317") {
                    fmIconMaterial.mainTexture = downloadedTexture;
                    fmIconObject.texture = downloadedTexture;
                } else if (lat == "36.1716") {
                    lvIconMaterial.mainTexture = downloadedTexture;
                    lvIconObject.texture = downloadedTexture;
                } else {
                    Debug.Log("Error: latitude does not match either location");
                }
            }
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

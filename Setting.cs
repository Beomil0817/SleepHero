using com.rfilkov.kinect;
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class Setting : MonoBehaviour
{
    string[] stringArray;

    public int screenW;
    public int screenH;
    public bool fullScreen;
    public bool cursorVisiable;
    public string HOST;
    public int PORT;
    public float reset_T;
    public float idle_T;
    public float false_T;
    public float min_Km;
    public float max_Km;
    public float leftright_Km;
    public float end_Text_T;

    //public AsyncClient asyncScript;
    public OnlyMatchFalse[] matchFalse_Scr;

    public KinectManager km_Scr;

    void Awake()
    {
        if (File.Exists("Setting.txt"))
        {
            FileStream file = new FileStream("Setting.txt", FileMode.Open, FileAccess.Read);

            StreamReader theReader = new StreamReader(file);

            using (theReader)
            {
                stringArray = theReader.ReadToEnd().Split('\n');

                screenW = int.Parse(stringArray[0].Split('=')[1].Trim());
                screenH = int.Parse(stringArray[1].Split('=')[1].Trim());
                fullScreen = bool.Parse(stringArray[2].Split('=')[1].Trim());
                cursorVisiable = bool.Parse(stringArray[3].Split('=')[1].Trim());
                HOST = stringArray[4].Split('=')[1].Trim();
                PORT = int.Parse(stringArray[5].Split('=')[1].Trim());
                reset_T = float.Parse(stringArray[6].Split('=')[1].Trim());
                idle_T = float.Parse(stringArray[7].Split('=')[1].Trim());
                false_T = float.Parse(stringArray[8].Split('=')[1].Trim());
                min_Km = float.Parse(stringArray[9].Split('=')[1].Trim());
                max_Km = float.Parse(stringArray[10].Split('=')[1].Trim());
                leftright_Km = float.Parse(stringArray[11].Split('=')[1].Trim());
                end_Text_T = float.Parse(stringArray[12].Split('=')[1].Trim());

                theReader.Close();
            }
            file.Close();

            Screen.SetResolution(screenW, screenH, fullScreen);
            Cursor.visible = cursorVisiable;

            for (int i = 0; i < matchFalse_Scr.Length; i++)
            {
                matchFalse_Scr[i].self_False_T = false_T;
            }

            km_Scr.minUserDistance = min_Km;
            km_Scr.maxUserDistance = max_Km;
            km_Scr.maxLeftRightDistance = leftright_Km;

            //asyncScript.HOST = HOST;
            //asyncScript.PORT = PORT;
        }
    }

    public bool ConnectCheck = false;

    public GameObject not_Connect_UI;

    Coroutine retryCoroutine;
    IEnumerator RetryConnectRoutine()
    {
        while (!km_Scr.kinectInitialized)
        {
            km_Scr.StopDepthSensors();

            // SDK 안정화 대기 (중요!!)
            yield return new WaitForSeconds(1f);

            km_Scr.StartDepthSensors();

            // 재시도 간격
            yield return new WaitForSeconds(2f);
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (Cursor.visible)
            {
                Cursor.visible = false;
                cursorVisiable = false;
            }
            else
            {
                Cursor.visible = true;
                cursorVisiable = true;
            }
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }

        if (!km_Scr.kinectInitialized)
        {
            not_Connect_UI.SetActive(true);

            if (retryCoroutine == null)
            {
                retryCoroutine = StartCoroutine(RetryConnectRoutine());
                Debug.Log("Retry Start");
            }
        }
        else
        {
            not_Connect_UI.SetActive(false);

            if (retryCoroutine != null)
            {
                StopCoroutine(retryCoroutine);
                retryCoroutine = null;
                Debug.Log("Retry Stop");
            }
        }
    }
}

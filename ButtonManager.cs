using com.rfilkov.components;
using com.rfilkov.kinect;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    public KinectManager km_Scr;
    public GameObject user_02;

    public Setting set_Scr;

    public GameObject[] Player_01_Hand_Cube;
    public GameObject[] Player_02_Hand_Cube;

    public GameObject[] Player_01_Foot_Cube;
    public GameObject[] Player_02_Foot_Cube;

    public RenderTexture video_RT;
    public VideoPlayer videoPlayer;
    public string TargetFolderName = "VOD";
    public List<string> FilePathList = new List<string>();
    public RenderTexture webm_RT;
    public VideoPlayer webmPlayer;

    public RenderTexture result_RT;
    public VideoPlayer resultPlayer;
    public RawImage result_RawImg;

    public bool Play_waiting = false;
    public float _Timer = 0;
    public float Reset_Timer;

    public GameObject Idle_UI;
    public bool Idle_waitiing = false;
    public float Idle_Timer;
    public Text Idle_Time_Text;
    public int Idle_User_Count;
    public GameObject[] Idle_Act_BG;
    public GameObject[] Idle_Act_Human;
    public bool solo = false;
    public bool duo = false;

    public GameObject Play_UI;
    public float Play_Score_01;
    public float Play_Score_02;
    public float total_Score;
    public GameObject[] Play_Act_BG;
    public GameObject[] Play_Act_Gauge;
    public GameObject[] Player_01_Level01_Cube;
    public GameObject[] Player_02_Level01_Cube;
    public GameObject[] Play_Match_01;
    public GameObject[] Play_Match_02;
    public GameObject[] Player_01_Level02_Cube;
    public GameObject[] Player_02_Level02_Cube;
    public GameObject Player_01_Level03_Cube;
    public GameObject Player_02_Level03_Cube;
    public GameObject Player_01_Level04_Cube;
    public GameObject Player_02_Level04_Cube;
    public bool Player_01_Level04_Left = false;
    public bool Player_01_Level04_Right = false;
    public bool Player_01_Level04_Double = false;
    public float Player_01_Level04_Time;
    public bool Player_02_Level04_Left = false;
    public bool Player_02_Level04_Right = false;
    public bool Player_02_Level04_Double = false;
    public float Player_02_Level04_Time;
    public bool Play_Level04 = false;
    public GameObject Player_01_Level05_Cube;
    public GameObject Player_02_Level05_Cube;
    public bool Player_01_Level05_Success = false;
    public bool Player_02_Level05_Success = false;
    public bool Play_Level05 = false;
    public GameObject solo_Result_UI;
    public GameObject duo_Result_UI;
    public GameObject Success_UI;
    public GameObject Fail_UI;
    public Text Player_01_Result_Score;
    public Text Player_01_Duo_Result_Score;
    public Text Player_02_Duo_Result_Score;
    public float duration = 1.5f; // 몇 초 동안 올라갈지
    public GameObject Ending_UI;
    public Image endAmount_01;
    public Image endAmount_02;
    public bool end_Pose_01 = false;
    public bool end_Pose_02 = false;
    public GameObject end_Pose_Perfect;
    public GameObject result_UI_Obj;
    public GameObject result_End_Text_Obj;

    private void Awake()
    {
        string folderPath = Path.GetFullPath(
            Path.Combine(Application.dataPath, "..", TargetFolderName)
        );

        //Debug.Log("VOD Folder Path: " + folderPath);

        if (!Directory.Exists(folderPath))
        {
            //Debug.LogError("Folder not found: " + folderPath);
            return;
        }

        FilePathList.Clear();

        foreach (FileInfo file in new DirectoryInfo(folderPath).GetFiles())
        {
            if (file.Extension == ".meta" || file.Name.StartsWith("._")) continue;

            if (file.Extension.Equals(".mp4", StringComparison.OrdinalIgnoreCase) ||
                file.Extension.Equals(".mov", StringComparison.OrdinalIgnoreCase) ||
                file.Extension.Equals(".mkv", StringComparison.OrdinalIgnoreCase))
            {
                FilePathList.Add(file.FullName);
            }
        }

        Reset_Timer = set_Scr.reset_T;
        Idle_Timer = set_Scr.idle_T;

        webmPlayer.loopPointReached += OnMovieFinished;
    }

    public void PlayVOD(int index)
    {
        if (index < 0 || index >= FilePathList.Count) return;

        videoPlayer.Stop();
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = FilePathList[index];
        videoPlayer.Play();        
    }

    public void PauseVOD(int index)
    {
        if (index < 0 || index >= FilePathList.Count) return;

        videoPlayer.Stop();
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = FilePathList[index];
        videoPlayer.Pause();
    }

    public void Result_PauseVOD(int index)
    {
        if (index < 0 || index >= FilePathList.Count) return;

        resultPlayer.Stop();
        resultPlayer.source = VideoSource.Url;
        resultPlayer.url = FilePathList[index];
        resultPlayer.Pause();
    }

    public void OnMovieFinished(VideoPlayer player)
    {
        Play_UI.SetActive(false);
        Ending_UI.SetActive(true);
        Debug.Log("FinishTest");
        if (solo)
        {
            float p1 = endAmount_01.fillAmount * 100;
            StartSoloScore(p1);
            if (Play_Score_01 > 19.5f)
            {
                StartCoroutine(Success_UI_ON());
            }
            else
            {
                StartCoroutine(Fail_UI_ON());
            }            
        }

        if (duo)
        {
            float p1 = endAmount_01.fillAmount * 100;
            float p2 = endAmount_02.fillAmount * 100;
            StartDuoScore(p1, p2);
            if (total_Score > 19.5f)
            {
                StartCoroutine(Success_UI_ON());
            }
            else
            {
                StartCoroutine(Fail_UI_ON());
            }
        }

        StartCoroutine(Ending_GamePlay());
    }

    IEnumerator Ending_GamePlay()
    {
        yield return new WaitForSeconds(set_Scr.end_Text_T);
        result_UI_Obj.SetActive(false);
        result_End_Text_Obj.SetActive(true);
    }

    private void Start()
    {
        video_RT.Release();
        webm_RT.Release();
        result_RT.Release();
        PlayVOD(0);
    }

    void Update()
    {
        Idle_User_Count = km_Scr.GetUsersCount();

        if (Idle_User_Count < 2)
        {
            user_02.SetActive(false);
        }

        if (Idle_User_Count == 2)
        {
            user_02.SetActive(true);
        }

        if (Idle_User_Count > 0)
        {
            _Timer = 0;

            if (!Play_waiting)
            {
                videoPlayer.isLooping = false;
                PauseVOD(1);
                Idle_UI.SetActive(true);
                Play_waiting = true;
            }

            if (Idle_UI.activeSelf)
            {
                if (!Idle_waitiing)
                {
                    Idle_Timer -= Time.deltaTime;
                    Idle_Time_Text.text = Idle_Timer.ToString("N0");
                    switch (Idle_User_Count)
                    {
                        case 1:
                            for (int i = 0; i < Idle_Act_BG.Length; i++)
                            {
                                Idle_Act_BG[i].SetActive(false);
                                Idle_Act_Human[i].SetActive(false);
                                Play_Act_BG[i].SetActive(true);
                                Play_Act_Gauge[i].SetActive(false);
                            }
                            Idle_Act_BG[0].SetActive(true);
                            Idle_Act_Human[0].SetActive(true);
                            Play_Act_BG[0].SetActive(false);
                            Play_Act_Gauge[0].SetActive(true);
                            break;
                        case 2:
                            for (int i = 0; i < Idle_Act_BG.Length; i++)
                            {
                                Idle_Act_BG[i].SetActive(true);
                                Idle_Act_Human[i].SetActive(true);
                                Play_Act_BG[i].SetActive(false);
                                Play_Act_Gauge[i].SetActive(true);                                
                            }
                            break;
                    }
                    if (Idle_Timer <= 0)
                    {
                        switch (Idle_User_Count)
                        {
                            case 1:
                                solo = true;
                                solo_Result_UI.SetActive(true);
                                break;
                            case 2:
                                duo = true;
                                duo_Result_UI.SetActive(true);
                                break;
                        }
                        Idle_UI.SetActive(false);
                        Play_UI.SetActive(true);
                        videoPlayer.Play();                        
                        webmPlayer.Play();
                        StartCoroutine(Level01_Playing());
                        StartCoroutine(Level02_Playing());
                        StartCoroutine(Level03_Playing());
                        StartCoroutine(Level04_Playing());
                        StartCoroutine(Result_UI());
                        Idle_waitiing = true;
                    }
                }
            }

            Play_Act_Gauge[0].GetComponent<FillFollower>().currentValue = Play_Score_01;
            Play_Act_Gauge[1].GetComponent<FillFollower>().currentValue = Play_Score_02;
        }
        else
        {
            if (!Idle_waitiing)
            {
                for (int i = 0; i < Idle_Act_BG.Length; i++)
                {
                    Idle_Act_BG[i].SetActive(false);
                    Idle_Act_Human[i].SetActive(false);
                    Play_Act_BG[i].SetActive(true);
                    Play_Act_Gauge[i].SetActive(false);
                }
            }

            if (Play_waiting)
            {
                _Timer += Time.deltaTime;
                if (_Timer > Reset_Timer)
                {
                    //_Timer = 0;
                    //PlayVOD(0);
                    //webmPlayer.Stop();
                    //webmPlayer.Pause();
                    //resultPlayer.Stop();

                    //Idle_UI.SetActive(false);
                    //Idle_Timer = set_Scr.idle_T;
                    //Idle_waitiing = false;
                    //Play_UI.SetActive(false);
                    //Play_Score_01 = 0;
                    //Play_Score_02 = 0;

                    //for (int i = 0; i < Player_01_Hand_Cube.Length; i++)
                    //{
                    //    Player_01_Hand_Cube[i].SetActive(false);
                    //    Player_02_Hand_Cube[i].SetActive(false);
                    //}

                    //for (int i = 0; i < Player_01_Foot_Cube.Length; i++)
                    //{
                    //    Player_01_Foot_Cube[i].SetActive(false);
                    //    Player_02_Foot_Cube[i].SetActive(false);
                    //}

                    //StopAllCoroutines();
                    //Play_waiting = false;
                    SceneManager.LoadScene(0);
                }
            }
        }

        if (Player_01_Level04_Left && Player_01_Level04_Right)
        {
            Player_01_Level04_Double = true;
            Player_01_Level04_Left = false;
            Player_01_Level04_Right = false;
            if (Player_01_Level04_Time <= 0.3f)
            {
                Play_Match_01[0].SetActive(true);
                Play_Score_01 += 1;
            }

            if (Player_01_Level04_Time > 0.3f)
            {
                Play_Match_01[1].SetActive(true);
                Play_Score_01 += 0.7f;
            }
        }

        if (duo)
        {
            if (Player_02_Level04_Left && Player_02_Level04_Right)
            {
                Player_02_Level04_Double = true;
                Player_02_Level04_Left = false;
                Player_02_Level04_Right = false;
                if (Player_02_Level04_Time <= 0.4f)
                {
                    Play_Match_02[0].SetActive(true);
                    Play_Score_02 += 1;
                }

                if (Player_02_Level04_Time > 0.4f)
                {
                    Play_Match_02[1].SetActive(true);
                    Play_Score_02 += 0.7f;
                }
            }
        }
    }

    IEnumerator Level01_Playing()
    {
        yield return new WaitForSeconds(27.8f);
        Player_01_Hand_Cube[0].SetActive(true);
        Player_02_Hand_Cube[0].SetActive(true);
        Player_01_Level01_Cube[1].SetActive(true);
        Player_02_Level01_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[1].SetActive(false);
        Player_02_Level01_Cube[1].SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level01_Cube[1].SetActive(true);
        Player_02_Level01_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[1].SetActive(false);
        Player_02_Level01_Cube[1].SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level01_Cube[1].SetActive(true);
        Player_02_Level01_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[1].SetActive(false);
        Player_02_Level01_Cube[1].SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level01_Cube[1].SetActive(true);
        Player_02_Level01_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[1].SetActive(false);
        Player_02_Level01_Cube[1].SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level01_Cube[0].SetActive(true);
        Player_02_Level01_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[0].SetActive(false);
        Player_02_Level01_Cube[0].SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level01_Cube[0].SetActive(true);
        Player_02_Level01_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[0].SetActive(false);
        Player_02_Level01_Cube[0].SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level01_Cube[0].SetActive(true);
        Player_02_Level01_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[0].SetActive(false);
        Player_02_Level01_Cube[0].SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level01_Cube[0].SetActive(true);
        Player_02_Level01_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level01_Cube[0].SetActive(false);
        Player_02_Level01_Cube[0].SetActive(false);
        Player_01_Hand_Cube[0].SetActive(false);
        Player_02_Hand_Cube[0].SetActive(false);
    }

    IEnumerator Level02_Playing()
    {
        yield return new WaitForSeconds(40f);
        for (int i = 0; i < Player_01_Foot_Cube.Length; i++)
        {
            Player_01_Foot_Cube[i].SetActive(true);
        }
        for (int i = 0; i < Player_02_Foot_Cube.Length; i++)
        {
            Player_02_Foot_Cube[i].SetActive(true);
        }
        Player_01_Level02_Cube[0].SetActive(true);
        Player_02_Level02_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[0].SetActive(false);
        Player_02_Level02_Cube[0].SetActive(false);

        yield return new WaitForSeconds(.2f);
        Player_01_Level02_Cube[1].SetActive(true);
        Player_02_Level02_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[1].SetActive(false);
        Player_02_Level02_Cube[1].SetActive(false);

        yield return new WaitForSeconds(.2f);
        Player_01_Level02_Cube[0].SetActive(true);
        Player_02_Level02_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[0].SetActive(false);
        Player_02_Level02_Cube[0].SetActive(false);

        yield return new WaitForSeconds(.2f);
        Player_01_Level02_Cube[1].SetActive(true);
        Player_02_Level02_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[1].SetActive(false);
        Player_02_Level02_Cube[1].SetActive(false);

        yield return new WaitForSeconds(.2f);
        Player_01_Level02_Cube[0].SetActive(true);
        Player_02_Level02_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[0].SetActive(false);
        Player_02_Level02_Cube[0].SetActive(false);

        yield return new WaitForSeconds(.2f);
        Player_01_Level02_Cube[1].SetActive(true);
        Player_02_Level02_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[1].SetActive(false);
        Player_02_Level02_Cube[1].SetActive(false);

        yield return new WaitForSeconds(.2f);
        Player_01_Level02_Cube[0].SetActive(true);
        Player_02_Level02_Cube[0].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[0].SetActive(false);
        Player_02_Level02_Cube[0].SetActive(false);

        yield return new WaitForSeconds(.2f);
        Player_01_Level02_Cube[1].SetActive(true);
        Player_02_Level02_Cube[1].SetActive(true);
        yield return new WaitForSeconds(.3f);
        Player_01_Level02_Cube[1].SetActive(false);
        Player_02_Level02_Cube[1].SetActive(false);
        for (int i = 0; i < Player_01_Foot_Cube.Length; i++)
        {
            Player_01_Foot_Cube[i].SetActive(false);
        }
        for (int i = 0; i < Player_02_Foot_Cube.Length; i++)
        {
            Player_02_Foot_Cube[i].SetActive(false);
        }
    }

    IEnumerator Level03_Playing()
    {
        yield return new WaitForSeconds(49f);
        Player_01_Hand_Cube[0].SetActive(true);
        Player_02_Hand_Cube[0].SetActive(true);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level03_Cube.SetActive(true);
        Player_02_Level03_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level03_Cube.SetActive(false);
        Player_02_Level03_Cube.SetActive(false);
        Player_01_Hand_Cube[0].SetActive(false);
        Player_02_Hand_Cube[0].SetActive(false);
    }

    IEnumerator Level04_Playing()
    {
        yield return new WaitForSeconds(61.3f);
        Play_Level04 = true;
        Player_01_Hand_Cube[0].SetActive(true);
        Player_02_Hand_Cube[0].SetActive(true);
        Player_01_Hand_Cube[1].SetActive(true);
        Player_02_Hand_Cube[1].SetActive(true);
        Player_01_Level04_Cube.SetActive(true);
        Player_02_Level04_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level04_Cube.SetActive(false);
        Player_02_Level04_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level04_Cube.SetActive(true);
        Player_02_Level04_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level04_Cube.SetActive(false);
        Player_02_Level04_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level04_Cube.SetActive(true);
        Player_02_Level04_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level04_Cube.SetActive(false);
        Player_02_Level04_Cube.SetActive(false);

        yield return new WaitForSeconds(.3f);
        Player_01_Level04_Cube.SetActive(true);
        Player_02_Level04_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level04_Cube.SetActive(false);
        Player_02_Level04_Cube.SetActive(false);

        yield return new WaitForSeconds(1.3f);
        Player_01_Level04_Cube.SetActive(true);
        Player_02_Level04_Cube.SetActive(true);
        yield return new WaitForSeconds(.7f);
        Player_01_Level04_Cube.SetActive(false);
        Player_02_Level04_Cube.SetActive(false);
        Player_01_Hand_Cube[0].SetActive(false);
        Player_02_Hand_Cube[0].SetActive(false);
        Player_01_Hand_Cube[1].SetActive(false);
        Player_02_Hand_Cube[1].SetActive(false);
    }

    IEnumerator Result_UI()
    {        
        yield return new WaitForSeconds(76f);
        Play_Level05 = true;
        Player_01_Hand_Cube[0].SetActive(true);
        Player_02_Hand_Cube[0].SetActive(true);
        Player_01_Level05_Cube.SetActive(true);
        Player_02_Level05_Cube.SetActive(true);
        yield return new WaitForSeconds(3f);
        Player_01_Hand_Cube[0].SetActive(false);
        Player_02_Hand_Cube[0].SetActive(false);
        Player_01_Level05_Cube.SetActive(false);
        Player_02_Level05_Cube.SetActive(false);
        yield return new WaitForSeconds(1f);
        if (solo)
        {
            //float p1 = endAmount_01.fillAmount * 100;
            //Player_01_Result_Score.text = p1.ToString("N0");

            if (Play_Score_01 > 19.5f)
            {
                Result_PauseVOD(2);
                if (end_Pose_01)
                {
                    //end_Pose_Perfect.SetActive(true);
                }
            }
            else
            {
                Result_PauseVOD(3);
            }
        }
        if (duo)
        {
            //float p1 = endAmount_01.fillAmount * 100;
            //float p2 = endAmount_02.fillAmount * 100;
            //Player_01_Duo_Result_Score.text = p1.ToString();
            //Player_02_Duo_Result_Score.text = p2.ToString();

            total_Score = (Play_Score_01 + Play_Score_02) / 2;
            if (total_Score > 19.5f)
            {
                Result_PauseVOD(2);
                if (end_Pose_01 && end_Pose_02)
                {
                    //end_Pose_Perfect.SetActive(true);
                }
            }
            else
            {
                Result_PauseVOD(3);
            }
        }
        yield return new WaitForSeconds(1f);
        result_RawImg.enabled = true;
        resultPlayer.Play();
    }

    IEnumerator Success_UI_ON()
    {
        yield return new WaitForSeconds(3f);
        Success_UI.SetActive(true);
    }

    IEnumerator Fail_UI_ON()
    {
        yield return new WaitForSeconds(3f);
        Fail_UI.SetActive(true);
    }

    public AudioSource scoreLoopAudio;
    public AudioSource scoreStopAudio;
    private Coroutine scoreCoroutine;
    [Header("Pre Finish Event")]
    public float preFinishTime = 0.5f; // 목표 도달 n초 전

    public void StartSoloScore(float target)
    {
        StopScoreRoutine();
        scoreCoroutine = StartCoroutine(CountUpScore_Solo(target));
    }

    public void StartDuoScore(float targetP1, float targetP2)
    {
        StopScoreRoutine();
        scoreCoroutine = StartCoroutine(CountUpScore_Duo(targetP1, targetP2));
    }

    void StopScoreRoutine()
    {
        if (scoreCoroutine != null)
        {
            StopCoroutine(scoreCoroutine);
            scoreCoroutine = null;
        }

        // 오디오도 여기서 같이 정리
        if (scoreLoopAudio != null)
        {
            scoreLoopAudio.Stop();
            scoreLoopAudio.loop = false;
        }
    }

    IEnumerator CountUpScore_Solo(float target)
    {
        float elapsed = 0f;
        float startScore = 0f;
        bool preFinishTriggered = false;

        // 오디오 시작
        if (scoreLoopAudio != null)
        {
            scoreLoopAudio.loop = true;
            scoreLoopAudio.Play();
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // 목표 도달 n초 전 트리거
            if (!preFinishTriggered && elapsed >= duration - preFinishTime)
            {
                preFinishTriggered = true;
                scoreStopAudio.Play();
            }

            float t = elapsed / duration;

            int currentScore = Mathf.RoundToInt(Mathf.Lerp(startScore, target, t));
            Player_01_Result_Score.text = currentScore.ToString("N0");

            yield return null;
        }

        // 마지막 값 보정
        Player_01_Result_Score.text = Mathf.RoundToInt(target).ToString("N0");

        // 오디오 종료
        StopScoreAudio();
    }

    IEnumerator CountUpScore_Duo(float targetP1, float targetP2)
    {
        float elapsed = 0f;
        bool preFinishTriggered = false;

        float startP1 = 0f;
        float startP2 = 0f;

        // 오디오 시작
        if (scoreLoopAudio != null)
        {
            scoreLoopAudio.loop = true;
            scoreLoopAudio.Play();
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // 목표 도달 n초 전 트리거
            if (!preFinishTriggered && elapsed >= duration - preFinishTime)
            {
                preFinishTriggered = true;
                scoreStopAudio.Play();
            }

            float t = elapsed / duration;

            int currentP1 = Mathf.RoundToInt(Mathf.Lerp(startP1, targetP1, t));
            int currentP2 = Mathf.RoundToInt(Mathf.Lerp(startP2, targetP2, t));

            Player_01_Duo_Result_Score.text = currentP1.ToString("N0");
            Player_02_Duo_Result_Score.text = currentP2.ToString("N0");

            yield return null;
        }

        // 마지막 값 보정
        Player_01_Duo_Result_Score.text = Mathf.RoundToInt(targetP1).ToString("N0");
        Player_02_Duo_Result_Score.text = Mathf.RoundToInt(targetP2).ToString("N0");

        scoreStopAudio.Play();

        // 오디오 종료
        StopScoreAudio();
    }

    void StopScoreAudio()
    {
        if (scoreLoopAudio == null) return;

        // 즉시 정지
        // scoreLoopAudio.Stop();

        // 자연스러운 페이드 아웃
        StartCoroutine(FadeOutScoreAudio(0.2f));        
    }

    IEnumerator FadeOutScoreAudio(float fadeTime)
    {
        float startVolume = scoreLoopAudio.volume;

        while (scoreLoopAudio.volume > 0f)
        {
            scoreLoopAudio.volume -= startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }

        scoreLoopAudio.Stop();
        scoreLoopAudio.volume = startVolume;
        scoreLoopAudio.loop = false;        
    }
}

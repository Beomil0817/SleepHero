using UnityEngine;

public class CollDetectManager : MonoBehaviour
{
    public ButtonManager btn_Scr;

    public int player_Index;

    public float _Get_Timer;

    public float hold_Timer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Left_01"))
        {
            other.GetComponent<CollMatchManager>().detect = true;
            _Get_Timer = other.GetComponent<CollMatchManager>().timer;
            switch (player_Index)
            {
                case 0:
                    if (_Get_Timer <= 0.2f)
                    {
                        btn_Scr.Play_Match_01[0].SetActive(true);
                        btn_Scr.Play_Score_01 += 1;
                    }

                    if (_Get_Timer > 0.2f)
                    {
                        btn_Scr.Play_Match_01[1].SetActive(true);
                        btn_Scr.Play_Score_01 += 0.7f;
                    }
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        if (_Get_Timer <= 0.2f)
                        {
                            btn_Scr.Play_Match_02[0].SetActive(true);
                            btn_Scr.Play_Score_02 += 1;
                        }

                        if (_Get_Timer > 0.2f)
                        {
                            btn_Scr.Play_Match_02[1].SetActive(true);
                            btn_Scr.Play_Score_02 += 0.7f;
                        }
                    }
                    break;
            }
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.CompareTag("Right_01"))
        {
            other.GetComponent<CollMatchManager>().detect = true;
            _Get_Timer = other.GetComponent<CollMatchManager>().timer;
            switch (player_Index)
            {
                case 0:
                    if (_Get_Timer <= 0.2f)
                    {
                        btn_Scr.Play_Match_01[0].SetActive(true);
                        btn_Scr.Play_Score_01 += 1;
                    }

                    if (_Get_Timer > 0.2f)
                    {
                        btn_Scr.Play_Match_01[1].SetActive(true);
                        btn_Scr.Play_Score_01 += 0.7f;
                    }
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        if (_Get_Timer <= 0.2f)
                        {
                            btn_Scr.Play_Match_02[0].SetActive(true);
                            btn_Scr.Play_Score_02 += 1;
                        }

                        if (_Get_Timer > 0.2f)
                        {
                            btn_Scr.Play_Match_02[1].SetActive(true);
                            btn_Scr.Play_Score_02 += 0.7f;
                        }
                    }
                    break;
            }
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.CompareTag("Left_Foot_01"))
        {
            other.GetComponent<CollMatchManager>().detect = true;
            _Get_Timer = other.GetComponent<CollMatchManager>().timer;
            switch (player_Index)
            {
                case 0:
                    if (_Get_Timer <= 0.1f)
                    {
                        btn_Scr.Play_Match_01[0].SetActive(true);
                        btn_Scr.Play_Score_01 += 1;
                    }

                    if (_Get_Timer > 0.1f)
                    {
                        btn_Scr.Play_Match_01[1].SetActive(true);
                        btn_Scr.Play_Score_01 += 0.7f;
                    }
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        if (_Get_Timer <= 0.1f)
                        {
                            btn_Scr.Play_Match_02[0].SetActive(true);
                            btn_Scr.Play_Score_02 += 1;
                        }

                        if (_Get_Timer > 0.1f)
                        {
                            btn_Scr.Play_Match_02[1].SetActive(true);
                            btn_Scr.Play_Score_02 += 0.7f;
                        }
                    }
                    break;
            }
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.CompareTag("Right_Foot_01"))
        {
            other.GetComponent<CollMatchManager>().detect = true;
            _Get_Timer = other.GetComponent<CollMatchManager>().timer;
            switch (player_Index)
            {
                case 0:
                    if (_Get_Timer <= 0.1f)
                    {
                        btn_Scr.Play_Match_01[0].SetActive(true);
                        btn_Scr.Play_Score_01 += 1;
                    }

                    if (_Get_Timer > 0.1f)
                    {
                        btn_Scr.Play_Match_01[1].SetActive(true);
                        btn_Scr.Play_Score_01 += 0.7f;
                    }
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        if (_Get_Timer <= 0.1f)
                        {
                            btn_Scr.Play_Match_02[0].SetActive(true);
                            btn_Scr.Play_Score_02 += 1;
                        }

                        if (_Get_Timer > 0.1f)
                        {
                            btn_Scr.Play_Match_02[1].SetActive(true);
                            btn_Scr.Play_Score_02 += 0.7f;
                        }
                    }
                    break;
            }
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.CompareTag("Center_01"))
        {
            other.GetComponent<CollMatchManager>().detect = true;
            _Get_Timer = other.GetComponent<CollMatchManager>().timer;
            switch (player_Index)
            {
                case 0:
                    if (_Get_Timer <= 0.2f)
                    {
                        btn_Scr.Play_Match_01[0].SetActive(true);
                        btn_Scr.Play_Score_01 += 1;
                    }

                    if (_Get_Timer > 0.2f)
                    {
                        btn_Scr.Play_Match_01[1].SetActive(true);
                        btn_Scr.Play_Score_01 += 0.7f;
                    }
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        if (_Get_Timer <= 0.2f)
                        {
                            btn_Scr.Play_Match_02[0].SetActive(true);
                            btn_Scr.Play_Score_02 += 1;
                        }

                        if (_Get_Timer > 0.2f)
                        {
                            btn_Scr.Play_Match_02[1].SetActive(true);
                            btn_Scr.Play_Score_02 += 0.7f;
                        }
                    }
                    break;
            }
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.CompareTag("Left_02"))
        {
            _Get_Timer = other.GetComponent<CollMatchManager>().timer;
            switch (player_Index)
            {
                case 0:
                    btn_Scr.Player_01_Level04_Left = true;
                    btn_Scr.Player_01_Level04_Time += _Get_Timer;
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        btn_Scr.Player_02_Level04_Left = true;
                        btn_Scr.Player_02_Level04_Time += _Get_Timer;
                    }
                    break;
            }
            other.gameObject.SetActive(false);
        }

        if (other.gameObject.CompareTag("Right_02"))
        {            
            _Get_Timer = other.GetComponent<CollMatchManager>().timer;
            switch (player_Index)
            {
                case 0:
                    btn_Scr.Player_01_Level04_Right = true;
                    btn_Scr.Player_01_Level04_Time += _Get_Timer;
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        btn_Scr.Player_02_Level04_Right = true;
                        btn_Scr.Player_02_Level04_Time += _Get_Timer;
                    }
                    break;
            }
            other.gameObject.SetActive(false);
        }
    }

    public bool once = false;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Up_01"))
        {
            hold_Timer += Time.deltaTime;
            switch (player_Index)
            {
                case 0:
                    if (hold_Timer > 1f)
                    {
                        if (!once)
                        {
                            //btn_Scr.Play_Match_01[0].SetActive(true);
                            btn_Scr.Play_Score_01 += 1;
                            btn_Scr.Player_01_Level05_Success = true;
                            btn_Scr.end_Pose_01 = true;
                            once = true;
                        }
                    }
                    break;
                case 1:
                    if (btn_Scr.duo)
                    {
                        if (hold_Timer > 1f)
                        {
                            if (!once)
                            {
                                //btn_Scr.Play_Match_02[0].SetActive(true);
                                btn_Scr.Play_Score_02 += 1;
                                btn_Scr.Player_02_Level05_Success = true;
                                btn_Scr.end_Pose_02 = true;
                                once = true;
                            }
                        }
                    }
                    break;
            }
        }
    }
}

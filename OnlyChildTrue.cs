using UnityEngine;

public class OnlyChildTrue : MonoBehaviour
{
    public ButtonManager btn_Scr;

    public int player_Index;

    private void OnEnable()
    {
        if (player_Index == 0)
        {
            btn_Scr.Player_01_Level04_Left = false;
            btn_Scr.Player_01_Level04_Right = false;
            btn_Scr.Player_01_Level04_Time = 0;
            btn_Scr.Player_01_Level04_Double = false;
        }
        if (btn_Scr.duo)
        {
            if (player_Index == 1)
            {
                btn_Scr.Player_02_Level04_Left = false;
                btn_Scr.Player_02_Level04_Right = false;
                btn_Scr.Player_02_Level04_Time = 0;
                btn_Scr.Player_02_Level04_Double = false;
            }
        }

        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            gameObject.transform.GetChild(i).gameObject.SetActive(true);
        }
    }

    private void OnDisable()
    {
        if (btn_Scr.Play_Level04)
        {
            if (player_Index == 0 && !btn_Scr.Player_01_Level04_Double)
            {
                btn_Scr.Play_Match_01[2].SetActive(true);
                btn_Scr.Play_Score_01 += 0.3f;
            }

            if (btn_Scr.duo)
            {
                if (player_Index == 1 && !btn_Scr.Player_02_Level04_Double)
                {
                    btn_Scr.Play_Match_02[2].SetActive(true);
                    btn_Scr.Play_Score_02 += 0.3f;
                }
            }
        }
    }
}

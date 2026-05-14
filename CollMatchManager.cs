using UnityEngine;

public class CollMatchManager : MonoBehaviour
{
    public ButtonManager btn_Scr;

    public int player_Index;

    public float timer;
    public bool detect = false;

    private void OnEnable()
    {
        timer = 0;
        detect = false;
    }

    private void Update()
    {
        timer += Time.deltaTime;
    }

    private void OnDisable()
    {
        timer = 0;
        if (!btn_Scr.Play_Level04)
        {
            if (player_Index == 0 && !detect)
            {
                btn_Scr.Play_Match_01[2].SetActive(true);
                btn_Scr.Play_Score_01 += 0.3f;
            }

            if (btn_Scr.duo)
            {
                if (player_Index == 1 && !detect)
                {
                    btn_Scr.Play_Match_02[2].SetActive(true);
                    btn_Scr.Play_Score_02 += 0.3f;
                }
            }
        }

        if (btn_Scr.Play_Level05)
        {
            if (player_Index == 0 && !btn_Scr.Player_01_Level05_Success)
            {
                //btn_Scr.Play_Match_01[2].SetActive(true);
                btn_Scr.Play_Score_01 += 0.3f;
            }

            if (btn_Scr.duo)
            {
                if (player_Index == 1 && !btn_Scr.Player_02_Level05_Success)
                {
                    //btn_Scr.Play_Match_02[2].SetActive(true);
                    btn_Scr.Play_Score_02 += 0.3f;
                }
            }
        }
    }
}

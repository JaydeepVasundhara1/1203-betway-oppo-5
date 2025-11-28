using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GrandnationalManager : MonoBehaviour
{
    public GameObject LevelsOfHollywood;
    public static GrandnationalManager Ins_;
    public int LevelsNumber;
    public GameObject ButtonBack;
    public List<Button> All_Levels_Btn;
    public List<GameObject> _Levels_;



    private void Awake()
    {
        if (Ins_ == null)
        {
            Ins_ = this;
        }
    }

    private void Start()
    {
        ALL_Reset();
    }

    public void Level_click(int LevlNumber)
    {
        for (int i = 0; i < _Levels_.Count; i++)
        {
            _Levels_[LevlNumber].gameObject.transform.GetChild(1).gameObject.transform.GetChild(0).gameObject.gameObject.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(0,0);
            _Levels_[i].gameObject.SetActive(false);
            _Levels_[LevlNumber].gameObject.SetActive(true);

        }

        //Debug.Log($"LevelsNumber {LevlNumber} _Levels_.Count {_Levels_.Count }");

        // After open contact us screen
        if (LevlNumber == _Levels_.Count - 1)
        {
            //Debug.Log("Contact US Open");
            ClearInputField();
        }
    }

    public void Home_click()
    {
        ALL_Reset();
        ButtonBack.SetActive(true);
    }

    void ALL_Reset()
    {
        for (int i = 0; i < _Levels_.Count; i++)
        {
            _Levels_[i].gameObject.SetActive(false);
        }

    }

    #region Contact-Us
    public TMP_InputField[] inputFields;
    public GameObject ConfirmationScreen;
    public GameObject warningText;

    public void OnClickSubmit()
    {
        int j = 0;
        for (int i = 0; i < inputFields.Length; i++)
        {
            if (inputFields[i].text != "")
            {
                j++;
            }
        }

        Debug.Log(j + " length.. " + inputFields.Length);

        if (j == inputFields.Length)
        {
            ConfirmationScreen.SetActive(true);
        }
        else
        {
            ActivateWarningText();
        }
    }

    public void ConfirmationScreenExitClick()
    {
        ConfirmationScreen.SetActive(false);
        ClearInputField();
    }
    private void ClearInputField()
    {
        for (int i = 0; i < inputFields.Length; i++)
        {
            inputFields[i].text = "";

        }

        DeactivateWarningText();
    }


    private void ActivateWarningText()
    {
        warningText.SetActive(true);
        Invoke(nameof(DeactivateWarningText), 2f);
    }

    public void DeactivateWarningText()
    {
        warningText.SetActive(false);
    }
    #endregion

    #region ExitSystem

    // Exit System
    public GameObject ExitScreen;
    private int quick_count;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            quick_count++;

            if (quick_count == 1)
            {
                StartCoroutine(ResetRoutine());
            }

            if (quick_count >= 2)
            {
                ExitScreen.SetActive(true);
            }
        }
    }

    public IEnumerator ResetRoutine()
    {
        yield return new WaitForSeconds(0.6f);

        if (quick_count == 1)
        {
            Reset();
        }
        quick_count = 0;
    }

    public void Reset()
    {
        Home_click();
    }


    public void ExitYesBtnClick()
    {
        Application.Quit();
    }

    public void ExitNoBtnClick()
    {
        ExitScreen.SetActive(false);
    }
    #endregion
}

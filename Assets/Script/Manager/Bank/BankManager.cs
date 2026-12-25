using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;


//Loan Data
[System.Serializable]
public class LoanData
{
    public float amount;
    public bool isBorrowed;
    public float interest;
    public int borrowDay;
    public int dueDay;
}

//Record Repayment Data
[System.Serializable]
public class RepaymentRecord //Use in Automatic Repayment
{
    public float principal;
    public float interest;
    public float totalAmount;
}

//Repayment UI Data
[System.Serializable]
public class RepaymentRow 
{
    public GameObject row;
    public TMP_Text principalText;
    public TMP_Text interestText;
    public TMP_Text deductedText;
}


public class BankManager : MonoBehaviour
{
    public static BankManager instance;

    //loan Related Variable
    [Header("Loan Variable")]
    public LoanData[] loanDatas;
    public Button[] borrowButtons;
    public Button[] repayButtons;




    //Repayment Related Variable
    [Header("Repayment Variable")]
    public List<RepaymentRecord> repaymentRecords = new List<RepaymentRecord>();
    public int repaymentDay;
    public GameObject repaymentPanel;
    public RepaymentRow[] repaymentRows;



    //Information Variable
    [Header("Information Variable")]
    public TMP_Text[] loanStatusTexts;
    public TMP_Text[] principalTexts;
    public TMP_Text[] interestTexts;
    public TMP_Text[] totalDueTexts;
    public TMP_Text[] dueDayTexts;
    public TMP_Text totalLoanDebtText;
    public TMP_Text[] upcomingLoanTexts;
    public TMP_Text[] upcomingDueTexts;
    public TMP_Text[] upcomingDateTexts;
    public TMP_Text balanceAfterRepaymentText;
    public TMP_Text repaymentDayText;
    public TMP_Text repaymentTotalText;
    public RectTransform upcomingPayments;
    public TMP_Text[] dueDayLabelTexts;


    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        RefreshLoanButtons();
        RefreshLoanInformation();
        RefreshAccountInformation();
        RefreshUpcomingPayments();
        RefreshRepaymentInformation();
    }

    public void RefreshBankUI()
    {
        RefreshLoanButtons();
        RefreshLoanInformation();
        RefreshAccountInformation();
        RefreshUpcomingPayments();
        RefreshRepaymentInformation();
    }




    //Borrow Related
    public void BorrowLoan(int index)
    {
        LoanData loan = loanDatas[index];

        if (loan.isBorrowed)
        {
            return;
        }

        GameManager.instance.playerController.money += loan.amount;
        loan.isBorrowed = true;
        loan.interest = 0f;
        loan.borrowDay = TimeManager.instance.currentDay;
        loan.dueDay = TimeManager.instance.currentDay + 1;
        RefreshLoanButtons();
        RefreshLoanInformation();
        RefreshAccountInformation();
        RefreshUpcomingPayments();
    }





    //Repay Loan Related
    public void RepayLoan(int index)
    {
        LoanData loan = loanDatas[index];

        if (!loan.isBorrowed)
        {
            return;
        }

        GameManager.instance.playerController.money -= loan.amount + loan.interest;
        loan.isBorrowed = false;
        loan.interest = 0f;
        loan.borrowDay = 0;
        loan.dueDay = 0;
        RefreshLoanButtons();
        RefreshLoanInformation();
        RefreshAccountInformation();
        RefreshUpcomingPayments();
    }

    private void AddRepaymentRecord(LoanData loan)
    {
        if (repaymentDay != TimeManager.instance.currentDay)
        {
            repaymentRecords.Clear();
            repaymentDay = TimeManager.instance.currentDay;
        }

        RepaymentRecord record = new RepaymentRecord();

        record.principal = loan.amount;
        record.interest = loan.interest;
        record.totalAmount = loan.amount + loan.interest;

        repaymentRecords.Add(record);
    }



    //Interest Related
    public void AddDailyInterest()
    {
        for (int i = 0; i < loanDatas.Length; i++)
        {
            LoanData loan = loanDatas[i];

            if (!loan.isBorrowed)
            {
                continue;
            }

            loan.interest += loan.amount * 0.015f;
        }

        RefreshLoanInformation();
        RefreshAccountInformation();
    }

    public void CheckLoanDue()
    {
        for (int i = 0; i < loanDatas.Length; i++)
        {
            LoanData loan = loanDatas[i];

            if (!loan.isBorrowed)
            {
                continue;
            }

            if (TimeManager.instance.currentDay < loan.dueDay)
            {
                continue;
            }

            GameManager.instance.playerController.money -= loan.amount + loan.interest;
            AddRepaymentRecord(loan);
            loan.isBorrowed = false;
            loan.interest = 0f;
            loan.borrowDay = 0;
            loan.dueDay = 0;
        }

        RefreshLoanButtons();
        RefreshLoanInformation();
        RefreshAccountInformation();
        RefreshRepaymentInformation();
    }

    //Bank UI Related
    private void RefreshLoanButtons()
    {
        for (int i = 0; i < loanDatas.Length; i++)
        {
            LoanData loan = loanDatas[i];

            borrowButtons[i].gameObject.SetActive(!loan.isBorrowed);
            repayButtons[i].gameObject.SetActive(loan.isBorrowed);

            loanStatusTexts[i].text = loan.isBorrowed ? "Borrowed" : "Available";
        }
    }

    private void RefreshLoanInformation()
    {
        for (int i = 0; i < loanDatas.Length; i++)
        {
            LoanData loan = loanDatas[i];

            principalTexts[i].text = string.Format("${0:F2}", loan.amount);
            interestTexts[i].text = string.Format("${0:F2}", loan.interest);
            totalDueTexts[i].text = string.Format("${0:F2}", loan.amount + loan.interest);
            RefreshDueDay(i);
        }
    }

    private void RefreshAccountInformation()
    {
        float totalLoanDebt = 0f;

        for (int i = 0; i < loanDatas.Length; i++)
        {
            if (!loanDatas[i].isBorrowed)
            {
                continue;
            }

            totalLoanDebt += loanDatas[i].amount + loanDatas[i].interest;
        }

        float balanceAfterRepayment = GameManager.instance.playerController.money - totalLoanDebt;

        totalLoanDebtText.text = string.Format("${0:F2}", totalLoanDebt);
        balanceAfterRepaymentText.text = string.Format("${0:F2}", balanceAfterRepayment);
    }


    private void RefreshUpcomingPayments()
    {
        for (int i = 0; i < loanDatas.Length; i++)
        {
            LoanData loan = loanDatas[i];

            if (loan.isBorrowed)
            {
                upcomingLoanTexts[i].text = string.Format("${0:F2}", loan.amount);
                upcomingDueTexts[i].text = string.Format("${0:F2}", loan.amount + loan.interest);
                upcomingDateTexts[i].text = string.Format("Day {0}", loan.dueDay);
            }
            else
            {
                upcomingLoanTexts[i].text = "-";
                upcomingDueTexts[i].text = "-";
                upcomingDateTexts[i].text = "-";
            }
        }
    }

    private void RefreshRepaymentInformation()
    {
        bool hasRecord = repaymentRecords.Count > 0;

        repaymentPanel.SetActive(hasRecord);

        if (!hasRecord)
        {
            upcomingPayments.anchoredPosition = new Vector2(0f, -258f);
            return;
        }

        upcomingPayments.anchoredPosition = new Vector2(0f, -518f);

        float totalAmount = 0f;

        for (int i = 0; i < repaymentRecords.Count; i++)
        {
            totalAmount += repaymentRecords[i].totalAmount;
        }

        repaymentDayText.text = string.Format("Day {0}", repaymentDay);
        repaymentTotalText.text = string.Format("-${0:F2}", totalAmount);
        RefreshRepaymentRows();
    }

    private void RefreshRepaymentRows()
    {
        for (int i = 0; i < repaymentRows.Length; i++)
        {
            RepaymentRow row = repaymentRows[i];

            if (i >= repaymentRecords.Count)
            {
                row.row.SetActive(false);
                continue;
            }

            row.row.SetActive(true);

            RepaymentRecord record = repaymentRecords[i];

            row.principalText.text = string.Format("${0:F0} loan", record.principal);
            row.interestText.text = string.Format("+ ${0:F2} interest", record.interest);
            row.deductedText.text = string.Format("-${0:F2}", record.totalAmount);
        }
    }

    private void RefreshDueDay(int index)
    {
        LoanData loan = loanDatas[index];

        if (loan.isBorrowed)
        {
            dueDayLabelTexts[index].text = "Due Date";
            dueDayTexts[index].text = string.Format("Day {0}", loan.dueDay);
        }
        else
        {
            int expectedDueDay = TimeManager.instance.currentDay + 1;

            dueDayLabelTexts[index].text = "Due if borrowed now";
            dueDayTexts[index].text = string.Format("Day {0}", expectedDueDay);
        }
    }
}

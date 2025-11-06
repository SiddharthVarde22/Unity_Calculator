using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

public class Calculator_Bodmas : MonoBehaviour
{
    StringBuilder m_totalInput = new StringBuilder();
    StringBuilder m_currentInput = new StringBuilder();

    private List<float> m_operands = new List<float>();
    private List<char> m_operators = new List<char>();

    [SerializeField] TextMeshProUGUI m_currentText, m_totalText;
    public void OnNumberPressed(char a_number)
    {
        if(a_number == CalculatorConstants.Discard)
        {
//#if UNITY_EDITOR
//            Debug.LogError("Input was wrong");
//#endif
            return;
        }
        if(m_currentInput.Length == 0)
        {
            if (a_number == CalculatorConstants.Dot)
            {
                SetCurrentInput(CalculatorConstants.Zero);
            }
            else if(a_number == CalculatorConstants.Zero)
            {
                OnClearPressed();
                return;
            }
        }

        if(ContainsDot(m_currentInput) && a_number == CalculatorConstants.Dot)
        {
            return;
        }
        SetCurrentInput(a_number);
//#if UNITY_EDITOR
//        Debug.Log(m_currentInput);
//#endif
    }
    public void OnOperatorPressed(char a_operator)
    {
        if(a_operator == CalculatorConstants.Discard)
        {
//#if UNITY_EDITOR
//            Debug.LogError("Wrong Input");
//#endif
            return;
        }

        if (m_currentInput.Length > 0)
        {
            AppendTotalInput(a_operator, true);
        }
        else if(m_totalInput.Length > 0)
        {
            ReplaceinTotalInput(a_operator, m_totalInput.Length - 1);
            m_operators[m_operators.Count - 1] = a_operator;
        }
//#if UNITY_EDITOR
//        Debug.Log(m_totalInput);
//#endif
    }
    public void OnClearPressed()
    {
        if(m_currentInput.Length > 0)
        {
            ClearCurrentInput();
            return;
        }
        ClearAllData();
//#if UNITY_EDITOR
//        Debug.Log(m_currentInput);
//#endif
    }
    public void OnTotalPressed()
    {
        if(m_currentInput.Length > 0)
        {
            AppendTotalInput(CalculatorConstants.Discard, false);
        }
        CalculateTotal();
        clearTotalInput();
    }
    private void AppendTotalInput(char a_operator, bool a_addOperator)
    {
        AppendTotalInput(m_currentInput);
        if (a_addOperator)
        {
            AppendTotalInput(a_operator);
            m_operators.Add(a_operator);
        }
        m_operands.Add(float.Parse(m_currentInput.ToString()));
        ClearCurrentInput();
//#if UNITY_EDITOR
//        Debug.Log(m_totalInput);
//#endif
    }
    private void ClearAllData()
    {
        m_operands.Clear();
        m_operators.Clear();
        ClearCurrentInput();
        clearTotalInput();
    }
    private void ReplaceinTotalInput(char a_char, int a_index)
    {
        m_totalInput[a_index] = a_char;
        m_totalText.SetText(m_totalInput);
    }
    private void AppendTotalInput(StringBuilder a_sbToAdd)
    {
        m_totalInput.Append(a_sbToAdd);
        m_totalText.SetText(m_totalInput);
    }
    private void AppendTotalInput(char a_char)
    {
        m_totalInput.Append(a_char);
        m_totalText.SetText(m_totalInput);
    }
    private void clearTotalInput()
    {
        m_totalInput.Clear();
        m_totalText.SetText(m_totalInput);
    }
    /// <summary>
    /// calculates and returns Total according to Bodmas Rule
    /// </summary>
    private void CalculateTotal()
    {
        float l_answer = 0;
        // removing an extra operator when Count of Operator's & operand's list is equal
        if (m_operators.Count > 0 && m_operators.Count == m_operands.Count)
        {
            m_operators.RemoveAt(m_operators.Count - 1);
        }

        for(int i = 0, l_length = CalculatorConstants.OperatorPresidence.Length; i < l_length; i++)
        {
            for (int j = 0; j < m_operators.Count; j++)
            {
                if (m_operators[j] == CalculatorConstants.OperatorPresidence[i])
                {
                    int l_operand1Index = j, l_operand2Index = j + 1;
                    l_answer = CalculateSingleEquation(m_operators[j], m_operands[l_operand1Index], m_operands[l_operand2Index]);
                    if(float.IsNaN(l_answer) || float.IsInfinity(l_answer))
                    {
                        ClearAllData();
                        SetCurrentInput(l_answer);
                        return;
                    }
                    m_operands.RemoveAt(l_operand2Index);
                    m_operands[l_operand1Index] = l_answer;
                    m_operators.RemoveAt(j);
                    j--;
                }
            }
        }
        if (m_operands.Count > 0)
        {
            l_answer = m_operands[0];
        }
        ClearAllData();
        SetCurrentInput(l_answer);
    }
    private float CalculateSingleEquation(char a_operator, float a_one, float a_two)
    {
        switch(a_operator)
        {
            case CalculatorConstants.Multiply:
                return Multiply(a_one, a_two);
            case CalculatorConstants.Divide:
                return Divide(a_one, a_two);
            case CalculatorConstants.Plus:
                return Add(a_one, a_two);
            case CalculatorConstants.Minus:
                return Substract(a_one, a_two);
        }
        return 0;
    }
    private void SetCurrentInput(char a_char)
    {
        m_currentInput.Append(a_char);
        m_currentText.SetText(m_currentInput);
    }
    private void SetCurrentInput(float a_value)
    {
        m_currentInput.Append(a_value);
        m_currentText.SetText(m_currentInput);
    }
    private void ClearCurrentInput()
    {
        m_currentInput.Clear();
        m_currentText.SetText(m_currentInput);
    }
    private bool IsOperator(char a_char)
    {
        switch(a_char)
        {
            case CalculatorConstants.Plus:
            case CalculatorConstants.Minus:
            case CalculatorConstants.Multiply:
            case CalculatorConstants.Divide:
                return true;
            default:
                return false;
        }
    }
    private bool ContainsDot(StringBuilder a_sbTocheck)
    {
        for(int i = 0, l_length = a_sbTocheck.Length; i < l_length; i++)
        {
            if(a_sbTocheck[i] == CalculatorConstants.Dot)
            {
                return true;
            }
        }

        return false;
    }
    private float Add(float a_one, float a_two)
    {
        return a_one + a_two;
    }
    private float Substract(float a_one, float a_two)
    {
        return a_one - a_two;
    }
    private float Multiply(float a_one, float a_two)
    {
        return a_one * a_two;
    }
    private float Divide(float a_one, float a_two)
    {
        float l_answer = 0;
        try
        {
            l_answer = a_one / a_two;
        }
        catch(System.DivideByZeroException ex)
        {
            if(a_one == 0)
            {
                return float.NaN;
            }
            return float.PositiveInfinity;
        }

        return l_answer;
    }
}

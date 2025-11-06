using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Input_Calcy : MonoBehaviour
{
    Calculator_InputActions m_inputActions;

    [SerializeField] Calculator_Bodmas m_calculator_Bodmas;

    private void Awake()
    {
        m_inputActions = new Calculator_InputActions();
        m_inputActions.Calculator.Enable();

        m_inputActions.Calculator.Numbers.performed += NumberPressed;
        m_inputActions.Calculator.Operators.performed += OperatorPressed;
        m_inputActions.Calculator.Total.performed += TotalPressed;
        m_inputActions.Calculator.Clear.performed += ClearPressed;
    }


    private void OnDestroy()
    {
        m_inputActions.Calculator.Numbers.performed -= NumberPressed;
        m_inputActions.Calculator.Operators.performed -= OperatorPressed;
    }
    private void NumberPressed(InputAction.CallbackContext a_callbackContext)
    {
        char l_input = CalculatorConstants.Discard;
        switch(a_callbackContext.control.name)
        {
            case "1":
            case "numpad1":
                l_input = '1';
                break;
            case "2":
            case "numpad2":
                l_input = '2';
                break;
            case "3":
            case "numpad3":
                l_input = '3';
                break;
            case "4":
            case "numpad4":
                l_input = '4';
                break;
            case "5":
            case "numpad5":
                l_input = '5';
                break;
            case "6":
            case "numpad6":
                l_input = '6';
                break;
            case "7":
            case "numpad7":
                l_input = '7';
                break;
            case "8":
            case "numpad8":
                l_input = '8';
                break;
            case "9":
            case "numpad9":
                l_input = '9';
                break;
            case "0":
            case "numpad0":
                l_input = '0';
                break;
            case "period":
            case "numpadPeriod":
                l_input = '.';
                break;
        }
        m_calculator_Bodmas.OnNumberPressed(l_input);
    }
    private void OperatorPressed(InputAction.CallbackContext a_callbackContext)
    {
        char l_input = CalculatorConstants.Discard;
        switch(a_callbackContext.control.name)
        {
            case "numpadPlus":
                l_input = CalculatorConstants.Plus;
                break;
            case "numpadMinus":
            case "minus":
                l_input = CalculatorConstants.Minus;
                break;
            case "numpadMultiply":
                l_input = CalculatorConstants.Multiply;
                break;
            case "numpadDivide":
                l_input = CalculatorConstants.Divide;
                break;
        }
        m_calculator_Bodmas.OnOperatorPressed(l_input);
    }
    private void TotalPressed(InputAction.CallbackContext a_callbackContext)
    {
        m_calculator_Bodmas.OnTotalPressed();
    }
    private void ClearPressed(InputAction.CallbackContext a_callbackContext)
    {
        m_calculator_Bodmas.OnClearPressed();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculatorConstants : MonoBehaviour
{
    public const char Plus = '+', Minus = '-', Multiply = 'X', Divide = '÷', Discard = 'q', Dot = '.', Zero = '0';
    public static readonly char[] OperatorPresidence = { Multiply, Divide, Plus, Minus };
}

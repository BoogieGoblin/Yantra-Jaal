// Script by Marcelli Michele

using System.Linq;
using UnityEngine;

public class PadLockPassword : Interactables
{
    [SerializeField] MoveRuller _moveRull;
    protected static int unlockPassword = 0;

    public int[] _numberPassword = {0,0,0,0};


    public void Password()
    {
        if (_moveRull._numberArray.SequenceEqual(_numberPassword))
        {
            unlockPassword = 1;


            // Es. Below the for loop to disable Blinking Material after the correct password
            for (int i = 0; i < _moveRull._rullers.Count; i++)
            {
                _moveRull._rullers[i].GetComponent<PadLockEmissionColor>()._isSelect = false;
                _moveRull._rullers[i].GetComponent<PadLockEmissionColor>().BlinkingMaterial();
            }

        }
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  static class WheelMath 
{
    

    public static float GetSpinAngle(int sliceIndex, int randomFullSpins, int sliceCount, float currentAngle)
    {


        
        
        float targetAngle = (sliceCount-sliceIndex) * GetAnglePerSlice(sliceCount);

        

        float deltaAngle = NormalizeAngle(targetAngle - currentAngle);

        float angleToSpin = currentAngle+deltaAngle + randomFullSpins * 360;

        return -angleToSpin;

    }

    public static float GetAnglePerSlice(int numberOfSlices)
    {
        return 360f / numberOfSlices;
    }


  

    private static float NormalizeAngle( float angle)
    {
        while ( angle < 0 )
        {
            angle += 360f;
        }

        while ( angle >360)
        {
            angle -= 360f;
        }

        return angle;
    }

    
}

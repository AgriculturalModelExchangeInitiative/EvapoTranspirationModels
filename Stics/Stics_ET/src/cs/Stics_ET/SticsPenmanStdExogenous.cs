using System;
using System.Collections.Generic;

public class SticsPenmanStdExogenous 
{
    private double _windSpeed;
    
    /// <summary>
    /// Constructor of the SticsPenmanStdExogenous component")
    /// </summary>  
    public SticsPenmanStdExogenous() { }
    
    
    public SticsPenmanStdExogenous(SticsPenmanStdExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            windSpeed = toCopy.windSpeed;
        }
    }
    public double windSpeed
    {
        get { return this._windSpeed; }
        set { this._windSpeed= value; } 
    }
}
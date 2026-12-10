using System;
using System.Collections.Generic;

public class SticsPenmanStdRate 
{
    private double _potentialEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPenmanStdRate component")
    /// </summary>  
    public SticsPenmanStdRate() { }
    
    
    public SticsPenmanStdRate(SticsPenmanStdRate toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            potentialEvapotranspiration = toCopy.potentialEvapotranspiration;
        }
    }
    public double potentialEvapotranspiration
    {
        get { return this._potentialEvapotranspiration; }
        set { this._potentialEvapotranspiration= value; } 
    }
}
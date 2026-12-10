using System;
using System.Collections.Generic;

public class SticsPenmanOriginalRate 
{
    private double _potentialEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPenmanOriginalRate component")
    /// </summary>  
    public SticsPenmanOriginalRate() { }
    
    
    public SticsPenmanOriginalRate(SticsPenmanOriginalRate toCopy, bool copyAll) // copy constructor 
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
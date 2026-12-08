using System;
using System.Collections.Generic;

public class SticsPenmanRate 
{
    private double _potentialEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPenmanRate component")
    /// </summary>  
    public SticsPenmanRate() { }
    
    
    public SticsPenmanRate(SticsPenmanRate toCopy, bool copyAll) // copy constructor 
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
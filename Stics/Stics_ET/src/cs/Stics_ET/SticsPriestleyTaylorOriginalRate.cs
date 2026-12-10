using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorOriginalRate 
{
    private double _potentialEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorOriginalRate component")
    /// </summary>  
    public SticsPriestleyTaylorOriginalRate() { }
    
    
    public SticsPriestleyTaylorOriginalRate(SticsPriestleyTaylorOriginalRate toCopy, bool copyAll) // copy constructor 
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
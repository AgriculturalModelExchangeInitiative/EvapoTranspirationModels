using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorStdRate 
{
    private double _potentialEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorStdRate component")
    /// </summary>  
    public SticsPriestleyTaylorStdRate() { }
    
    
    public SticsPriestleyTaylorStdRate(SticsPriestleyTaylorStdRate toCopy, bool copyAll) // copy constructor 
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
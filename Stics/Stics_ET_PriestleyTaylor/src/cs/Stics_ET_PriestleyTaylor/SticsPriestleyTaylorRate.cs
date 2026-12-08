using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorRate 
{
    private double _potentialEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorRate component")
    /// </summary>  
    public SticsPriestleyTaylorRate() { }
    
    
    public SticsPriestleyTaylorRate(SticsPriestleyTaylorRate toCopy, bool copyAll) // copy constructor 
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
using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorRate 
{
    private double _referenceEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorRate component")
    /// </summary>  
    public SticsPriestleyTaylorRate() { }
    
    
    public SticsPriestleyTaylorRate(SticsPriestleyTaylorRate toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            referenceEvapotranspiration = toCopy.referenceEvapotranspiration;
        }
    }
    public double referenceEvapotranspiration
    {
        get { return this._referenceEvapotranspiration; }
        set { this._referenceEvapotranspiration= value; } 
    }
}
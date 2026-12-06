using System;
using System.Collections.Generic;

public class SticsPenmanRate 
{
    private double _referenceEvapotranspiration;
    
    /// <summary>
    /// Constructor of the SticsPenmanRate component")
    /// </summary>  
    public SticsPenmanRate() { }
    
    
    public SticsPenmanRate(SticsPenmanRate toCopy, bool copyAll) // copy constructor 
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
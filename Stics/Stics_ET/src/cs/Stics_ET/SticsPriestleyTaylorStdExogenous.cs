using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorStdExogenous 
{
    private double _netRadiation;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorStdExogenous component")
    /// </summary>  
    public SticsPriestleyTaylorStdExogenous() { }
    
    
    public SticsPriestleyTaylorStdExogenous(SticsPriestleyTaylorStdExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            netRadiation = toCopy.netRadiation;
        }
    }
    public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
    }
}
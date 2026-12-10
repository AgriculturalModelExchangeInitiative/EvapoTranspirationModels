using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorOriginalExogenous 
{
    private double _meanTemperature;
    private double _globalRadiation;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorOriginalExogenous component")
    /// </summary>  
    public SticsPriestleyTaylorOriginalExogenous() { }
    
    
    public SticsPriestleyTaylorOriginalExogenous(SticsPriestleyTaylorOriginalExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            meanTemperature = toCopy.meanTemperature;
            globalRadiation = toCopy.globalRadiation;
        }
    }
    public double meanTemperature
    {
        get { return this._meanTemperature; }
        set { this._meanTemperature= value; } 
    }
    public double globalRadiation
    {
        get { return this._globalRadiation; }
        set { this._globalRadiation= value; } 
    }
}
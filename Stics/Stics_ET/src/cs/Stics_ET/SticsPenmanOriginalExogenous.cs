using System;
using System.Collections.Generic;

public class SticsPenmanOriginalExogenous 
{
    private double _meanTemperature;
    private double _vapourPressure;
    private int _dayOfYear;
    private double _globalRadiation;
    private double _windSpeed;
    
    /// <summary>
    /// Constructor of the SticsPenmanOriginalExogenous component")
    /// </summary>  
    public SticsPenmanOriginalExogenous() { }
    
    
    public SticsPenmanOriginalExogenous(SticsPenmanOriginalExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            meanTemperature = toCopy.meanTemperature;
            vapourPressure = toCopy.vapourPressure;
            dayOfYear = toCopy.dayOfYear;
            globalRadiation = toCopy.globalRadiation;
            windSpeed = toCopy.windSpeed;
        }
    }
    public double meanTemperature
    {
        get { return this._meanTemperature; }
        set { this._meanTemperature= value; } 
    }
    public double vapourPressure
    {
        get { return this._vapourPressure; }
        set { this._vapourPressure= value; } 
    }
    public int dayOfYear
    {
        get { return this._dayOfYear; }
        set { this._dayOfYear= value; } 
    }
    public double globalRadiation
    {
        get { return this._globalRadiation; }
        set { this._globalRadiation= value; } 
    }
    public double windSpeed
    {
        get { return this._windSpeed; }
        set { this._windSpeed= value; } 
    }
}
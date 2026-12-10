using System;
using System.Collections.Generic;

public class SticsPenmanOriginalAuxiliary 
{
    private double _psychrometricConstant;
    private double _latentHeat;
    private double _slopeVapourPressure;
    private double _saturationDeficit;
    private double _saturationVapourPressure;
    private double _extraterrestrialRadiation;
    private double _solarDeclination;
    private double _insolationFraction;
    private double _netLongwaveRadiation;
    private double _netRadiation;
    
    /// <summary>
    /// Constructor of the SticsPenmanOriginalAuxiliary component")
    /// </summary>  
    public SticsPenmanOriginalAuxiliary() { }
    
    
    public SticsPenmanOriginalAuxiliary(SticsPenmanOriginalAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            psychrometricConstant = toCopy.psychrometricConstant;
            latentHeat = toCopy.latentHeat;
            slopeVapourPressure = toCopy.slopeVapourPressure;
            saturationDeficit = toCopy.saturationDeficit;
            saturationVapourPressure = toCopy.saturationVapourPressure;
            extraterrestrialRadiation = toCopy.extraterrestrialRadiation;
            solarDeclination = toCopy.solarDeclination;
            insolationFraction = toCopy.insolationFraction;
            netLongwaveRadiation = toCopy.netLongwaveRadiation;
            netRadiation = toCopy.netRadiation;
        }
    }
    public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }
    public double latentHeat
    {
        get { return this._latentHeat; }
        set { this._latentHeat= value; } 
    }
    public double slopeVapourPressure
    {
        get { return this._slopeVapourPressure; }
        set { this._slopeVapourPressure= value; } 
    }
    public double saturationDeficit
    {
        get { return this._saturationDeficit; }
        set { this._saturationDeficit= value; } 
    }
    public double saturationVapourPressure
    {
        get { return this._saturationVapourPressure; }
        set { this._saturationVapourPressure= value; } 
    }
    public double extraterrestrialRadiation
    {
        get { return this._extraterrestrialRadiation; }
        set { this._extraterrestrialRadiation= value; } 
    }
    public double solarDeclination
    {
        get { return this._solarDeclination; }
        set { this._solarDeclination= value; } 
    }
    public double insolationFraction
    {
        get { return this._insolationFraction; }
        set { this._insolationFraction= value; } 
    }
    public double netLongwaveRadiation
    {
        get { return this._netLongwaveRadiation; }
        set { this._netLongwaveRadiation= value; } 
    }
    public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
    }
}
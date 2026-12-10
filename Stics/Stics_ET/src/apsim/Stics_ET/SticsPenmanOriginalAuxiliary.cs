using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// auxiliary variables class of the SticsPenmanOriginal component
/// </summary>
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
    /// Constructor SticsPenmanOriginalAuxiliary domain class
    /// </summary>
    public SticsPenmanOriginalAuxiliary() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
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

    /// <summary>
    /// Gets and sets the psychrometric constant; STICS gamma
    /// </summary>
    [Description("psychrometric constant; STICS gamma")] 
    [Units("mbar degC-1")] 
    public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }

    /// <summary>
    /// Gets and sets the latent heat of vaporisation; STICS L
    /// </summary>
    [Description("latent heat of vaporisation; STICS L")] 
    [Units("MJ kg-1")] 
    public double latentHeat
    {
        get { return this._latentHeat; }
        set { this._latentHeat= value; } 
    }

    /// <summary>
    /// Gets and sets the slope of the saturation vapour pressure curve; STICS delt or deltat
    /// </summary>
    [Description("slope of the saturation vapour pressure curve; STICS delt or deltat")] 
    [Units("mbar degC-1")] 
    public double slopeVapourPressure
    {
        get { return this._slopeVapourPressure; }
        set { this._slopeVapourPressure= value; } 
    }

    /// <summary>
    /// Gets and sets the saturation vapour pressure deficit; STICS dsat
    /// </summary>
    [Description("saturation vapour pressure deficit; STICS dsat")] 
    [Units("mbar")] 
    public double saturationDeficit
    {
        get { return this._saturationDeficit; }
        set { this._saturationDeficit= value; } 
    }

    /// <summary>
    /// Gets and sets the saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)
    /// </summary>
    [Description("saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)")] 
    [Units("mbar")] 
    public double saturationVapourPressure
    {
        get { return this._saturationVapourPressure; }
        set { this._saturationVapourPressure= value; } 
    }

    /// <summary>
    /// Gets and sets the daily extraterrestrial radiation; STICS rgex
    /// </summary>
    [Description("daily extraterrestrial radiation; STICS rgex")] 
    [Units("MJ m-2 d-1")] 
    public double extraterrestrialRadiation
    {
        get { return this._extraterrestrialRadiation; }
        set { this._extraterrestrialRadiation= value; } 
    }

    /// <summary>
    /// Gets and sets the solar declination
    /// </summary>
    [Description("solar declination")] 
    [Units("rad")] 
    public double solarDeclination
    {
        get { return this._solarDeclination; }
        set { this._solarDeclination= value; } 
    }

    /// <summary>
    /// Gets and sets the relative insolation fraction; STICS fracinsol
    /// </summary>
    [Description("relative insolation fraction; STICS fracinsol")] 
    [Units("")] 
    public double insolationFraction
    {
        get { return this._insolationFraction; }
        set { this._insolationFraction= value; } 
    }

    /// <summary>
    /// Gets and sets the net outgoing longwave radiation; STICS Rglo
    /// </summary>
    [Description("net outgoing longwave radiation; STICS Rglo")] 
    [Units("MJ m-2 d-1")] 
    public double netLongwaveRadiation
    {
        get { return this._netLongwaveRadiation; }
        set { this._netLongwaveRadiation= value; } 
    }

    /// <summary>
    /// Gets and sets the net radiation; STICS rnetpen, protocol NETRAD
    /// </summary>
    [Description("net radiation; STICS rnetpen, protocol NETRAD")] 
    [Units("MJ m-2 d-1")] 
    public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
    }

}
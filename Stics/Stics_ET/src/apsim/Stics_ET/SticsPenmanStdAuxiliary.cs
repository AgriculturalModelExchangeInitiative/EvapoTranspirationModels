using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// auxiliary variables class of the SticsPenmanStd component
/// </summary>
public class SticsPenmanStdAuxiliary
{
    private double _netRadiation;
    private double _slopeVapourPressure;
    private double _saturationDeficit;
    private double _psychrometricConstant;

    /// <summary>
    /// Constructor SticsPenmanStdAuxiliary domain class
    /// </summary>
    public SticsPenmanStdAuxiliary() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPenmanStdAuxiliary(SticsPenmanStdAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            netRadiation = toCopy.netRadiation;
            slopeVapourPressure = toCopy.slopeVapourPressure;
            saturationDeficit = toCopy.saturationDeficit;
            psychrometricConstant = toCopy.psychrometricConstant;
        }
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

    /// <summary>
    /// Gets and sets the slope of the saturation vapour pressure curve; STICS deltat
    /// </summary>
    [Description("slope of the saturation vapour pressure curve; STICS deltat")] 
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
    /// Gets and sets the psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
    /// </summary>
    [Description("psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10")] 
    [Units("mbar degC-1")] 
    public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }

}
using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// auxiliary variables class of the AMEIRefETPlus component
/// </summary>
public class AMEIRefETPlusAuxiliary
{
    private double _stomata_resistance;
    private double _declination;
    private double _astronomic_daylength;
    private double _effective_daylength;
    private double _photoperiodic_daylength;
    private double _actual_global_radiation;
    private double _clear_day_radiation;
    private double _overcast_day_radiation;
    private double _phot_act_radiation_mean;
    private double _reference_evapotranspiration;
    private double _extraterrestrial_radiation;
    private double _saturated_vapor_pressure;
    private double _vapor_pressure;
    private double _net_radiation;
    private double _saturation_vapor_pressure_deficit;

    /// <summary>
    /// Constructor AMEIRefETPlusAuxiliary domain class
    /// </summary>
    public AMEIRefETPlusAuxiliary() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public AMEIRefETPlusAuxiliary(AMEIRefETPlusAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            stomata_resistance = toCopy.stomata_resistance;
            declination = toCopy.declination;
            astronomic_daylength = toCopy.astronomic_daylength;
            effective_daylength = toCopy.effective_daylength;
            photoperiodic_daylength = toCopy.photoperiodic_daylength;
            actual_global_radiation = toCopy.actual_global_radiation;
            clear_day_radiation = toCopy.clear_day_radiation;
            overcast_day_radiation = toCopy.overcast_day_radiation;
            phot_act_radiation_mean = toCopy.phot_act_radiation_mean;
            reference_evapotranspiration = toCopy.reference_evapotranspiration;
            extraterrestrial_radiation = toCopy.extraterrestrial_radiation;
            saturated_vapor_pressure = toCopy.saturated_vapor_pressure;
            vapor_pressure = toCopy.vapor_pressure;
            net_radiation = toCopy.net_radiation;
            saturation_vapor_pressure_deficit = toCopy.saturation_vapor_pressure_deficit;
        }
    }

    /// <summary>
    /// Gets and sets the stomata resistance (FAO default value is 100)
    /// </summary>
    [Description("stomata resistance (FAO default value is 100)")] 
    [Units("s/m")] 
    public double stomata_resistance
    {
        get { return this._stomata_resistance; }
        set { this._stomata_resistance= value; } 
    }

    /// <summary>
    /// Gets and sets the declination
    /// </summary>
    [Description("declination")] 
    [Units("degree")] 
    public double declination
    {
        get { return this._declination; }
        set { this._declination= value; } 
    }

    /// <summary>
    /// Gets and sets the astronomic_daylength
    /// </summary>
    [Description("astronomic_daylength")] 
    [Units("h")] 
    public double astronomic_daylength
    {
        get { return this._astronomic_daylength; }
        set { this._astronomic_daylength= value; } 
    }

    /// <summary>
    /// Gets and sets the effective_daylength
    /// </summary>
    [Description("effective_daylength")] 
    [Units("h")] 
    public double effective_daylength
    {
        get { return this._effective_daylength; }
        set { this._effective_daylength= value; } 
    }

    /// <summary>
    /// Gets and sets the photoperiodic_daylength
    /// </summary>
    [Description("photoperiodic_daylength")] 
    [Units("h")] 
    public double photoperiodic_daylength
    {
        get { return this._photoperiodic_daylength; }
        set { this._photoperiodic_daylength= value; } 
    }

    /// <summary>
    /// Gets and sets the global radiation: the input global_radiation if > 0, otherwise estimated from sunshine_hours and extraterrestrial radiation
    /// </summary>
    [Description("global radiation: the input global_radiation if > 0, otherwise estimated from sunshine_hours and extraterrestrial radiation")] 
    [Units("MJ/m2")] 
    public double actual_global_radiation
    {
        get { return this._actual_global_radiation; }
        set { this._actual_global_radiation= value; } 
    }

    /// <summary>
    /// Gets and sets the clear_day_radiation
    /// </summary>
    [Description("clear_day_radiation")] 
    [Units("J/m2")] 
    public double clear_day_radiation
    {
        get { return this._clear_day_radiation; }
        set { this._clear_day_radiation= value; } 
    }

    /// <summary>
    /// Gets and sets the overcast_day_radiation
    /// </summary>
    [Description("overcast_day_radiation")] 
    [Units("J/m2")] 
    public double overcast_day_radiation
    {
        get { return this._overcast_day_radiation; }
        set { this._overcast_day_radiation= value; } 
    }

    /// <summary>
    /// Gets and sets the phot_act_radiation_mean
    /// </summary>
    [Description("phot_act_radiation_mean")] 
    [Units("J/m2")] 
    public double phot_act_radiation_mean
    {
        get { return this._phot_act_radiation_mean; }
        set { this._phot_act_radiation_mean= value; } 
    }

    /// <summary>
    /// Gets and sets the reference evapotranspiration (ET0)
    /// </summary>
    [Description("reference evapotranspiration (ET0)")] 
    [Units("mm")] 
    public double reference_evapotranspiration
    {
        get { return this._reference_evapotranspiration; }
        set { this._reference_evapotranspiration= value; } 
    }

    /// <summary>
    /// Gets and sets the extraterrestrial_radiation
    /// </summary>
    [Description("extraterrestrial_radiation")] 
    [Units("MJ/m2")] 
    public double extraterrestrial_radiation
    {
        get { return this._extraterrestrial_radiation; }
        set { this._extraterrestrial_radiation= value; } 
    }

    /// <summary>
    /// Gets and sets the saturated vapor pressure
    /// </summary>
    [Description("saturated vapor pressure")] 
    [Units("kPa")] 
    public double saturated_vapor_pressure
    {
        get { return this._saturated_vapor_pressure; }
        set { this._saturated_vapor_pressure= value; } 
    }

    /// <summary>
    /// Gets and sets the vapor pressure from relative humidity and saturated vapor pressure
    /// </summary>
    [Description("vapor pressure from relative humidity and saturated vapor pressure")] 
    [Units("kPa")] 
    public double vapor_pressure
    {
        get { return this._vapor_pressure; }
        set { this._vapor_pressure= value; } 
    }

    /// <summary>
    /// Gets and sets the net_radiation
    /// </summary>
    [Description("net_radiation")] 
    [Units("MJ/m2")] 
    public double net_radiation
    {
        get { return this._net_radiation; }
        set { this._net_radiation= value; } 
    }

    /// <summary>
    /// Gets and sets the saturation vapor pressure deficit
    /// </summary>
    [Description("saturation vapor pressure deficit")] 
    [Units("kPa")] 
    public double saturation_vapor_pressure_deficit
    {
        get { return this._saturation_vapor_pressure_deficit; }
        set { this._saturation_vapor_pressure_deficit= value; } 
    }

}
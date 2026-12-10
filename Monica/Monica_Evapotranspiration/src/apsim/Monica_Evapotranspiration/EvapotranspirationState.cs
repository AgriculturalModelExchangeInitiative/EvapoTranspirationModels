using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// state variables class of the Evapotranspiration component
/// </summary>
public class EvapotranspirationState
{
    private double _surface_water_storage;
    private double[] _soil_moisture;

    /// <summary>
    /// Constructor EvapotranspirationState domain class
    /// </summary>
    public EvapotranspirationState() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public EvapotranspirationState(EvapotranspirationState toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            surface_water_storage = toCopy.surface_water_storage;
            soil_moisture = new double[toCopy.soil_moisture.Length];
        for (int i = 0; i < toCopy.soil_moisture.Length; i++)
            { soil_moisture[i] = toCopy.soil_moisture[i]; }
    
        }
    }

    /// <summary>
    /// Gets and sets the Simulates a virtual layer that contains the surface water
    /// </summary>
    [Description("Simulates a virtual layer that contains the surface water")] 
    [Units("mm")] 
    public double surface_water_storage
    {
        get { return this._surface_water_storage; }
        set { this._surface_water_storage= value; } 
    }

    /// <summary>
    /// Gets and sets the soil moisture array
    /// </summary>
    [Description("soil moisture array")] 
    [Units("m3/m3")] 
    public double[] soil_moisture
    {
        get { return this._soil_moisture; }
        set { this._soil_moisture= value; } 
    }

}
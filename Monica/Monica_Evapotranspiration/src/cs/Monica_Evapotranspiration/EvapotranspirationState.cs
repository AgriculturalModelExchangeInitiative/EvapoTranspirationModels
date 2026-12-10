using System;
using System.Collections.Generic;
public class EvapotranspirationState 
{
    private double _surface_water_storage;
    private double[] _soil_moisture;
    
    /// <summary>
    /// Constructor of the EvapotranspirationState component")
    /// </summary>  
    public EvapotranspirationState() { }
    
    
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
    public double surface_water_storage
    {
        get { return this._surface_water_storage; }
        set { this._surface_water_storage= value; } 
    }
    public double[] soil_moisture
    {
        get { return this._soil_moisture; }
        set { this._soil_moisture= value; } 
    }
}
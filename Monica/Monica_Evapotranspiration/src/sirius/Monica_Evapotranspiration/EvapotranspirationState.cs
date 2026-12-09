
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualityEvapotranspiration.DomainClass
{
    public class EvapotranspirationState : ICloneable, IDomainClass
    {
        private double _surface_water_storage;
        private double[] _soil_moisture;
        private ParametersIO _parametersIO;

        public EvapotranspirationState()
        {
            _parametersIO = new ParametersIO(this);
        }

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

                public string Description
                {
                    get { return "EvapotranspirationState of the component";}
                }

                public string URL
                {
                    get { return "http://" ;}
                }

                public virtual IDictionary<string, PropertyInfo> PropertiesDescription
                {
                    get { return _parametersIO.GetCachedProperties(typeof(IDomainClass));}
                }

                public virtual Boolean ClearValues()
                {
                     _surface_water_storage = default(double);
                     _soil_moisture = new double[no_of_soil_moisture_layers];
                    return true;
                }

                public virtual Object Clone()
                {
                    IDomainClass myclass = (IDomainClass) this.MemberwiseClone();
                    _parametersIO.PopulateClonedCopy(myclass);
                    return myclass;
                }
            }
        }
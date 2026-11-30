
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualityAMEIRefETplus.DomainClass
                        {
                            public class AMEIRefETplusExogenous : ICloneable, IDomainClass
                            {
                                private double _global_radiation;
                                private int _julian_day;
                                private double _sunshine_hours;
                                private double _max_air_temperature;
                                private double _min_air_temperature;
                                private double _relative_humidity;
                                private double _mean_air_temperature;
                                private double _wind_speed;
                                private double _wind_speed_height;
                                private ParametersIO _parametersIO;

                                public AMEIRefETplusExogenous()
                                {
                                    _parametersIO = new ParametersIO(this);
                                }

                                public AMEIRefETplusExogenous(AMEIRefETplusExogenous toCopy, bool copyAll) // copy constructor 
                                {
                                    if (copyAll)
                                    {
                                                global_radiation = toCopy.global_radiation;
                                                julian_day = toCopy.julian_day;
                                                sunshine_hours = toCopy.sunshine_hours;
                                                max_air_temperature = toCopy.max_air_temperature;
                                                min_air_temperature = toCopy.min_air_temperature;
                                                relative_humidity = toCopy.relative_humidity;
                                                mean_air_temperature = toCopy.mean_air_temperature;
                                                wind_speed = toCopy.wind_speed;
                                                wind_speed_height = toCopy.wind_speed_height;
                                            }
                                        }

                                        public double global_radiation
    {
        get { return this._global_radiation; }
        set { this._global_radiation= value; } 
    }
                                        public int julian_day
    {
        get { return this._julian_day; }
        set { this._julian_day= value; } 
    }
                                        public double sunshine_hours
    {
        get { return this._sunshine_hours; }
        set { this._sunshine_hours= value; } 
    }
                                        public double max_air_temperature
    {
        get { return this._max_air_temperature; }
        set { this._max_air_temperature= value; } 
    }
                                        public double min_air_temperature
    {
        get { return this._min_air_temperature; }
        set { this._min_air_temperature= value; } 
    }
                                        public double relative_humidity
    {
        get { return this._relative_humidity; }
        set { this._relative_humidity= value; } 
    }
                                        public double mean_air_temperature
    {
        get { return this._mean_air_temperature; }
        set { this._mean_air_temperature= value; } 
    }
                                        public double wind_speed
    {
        get { return this._wind_speed; }
        set { this._wind_speed= value; } 
    }
                                        public double wind_speed_height
    {
        get { return this._wind_speed_height; }
        set { this._wind_speed_height= value; } 
    }

                                        public string Description
                                        {
                                            get { return "AMEIRefETplusExogenous of the component";}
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
                                             _global_radiation = default(double);
                                             _julian_day = default(int);
                                             _sunshine_hours = default(double);
                                             _max_air_temperature = default(double);
                                             _min_air_temperature = default(double);
                                             _relative_humidity = default(double);
                                             _mean_air_temperature = default(double);
                                             _wind_speed = default(double);
                                             _wind_speed_height = default(double);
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
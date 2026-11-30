
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualityAMEIRefETplus.DomainClass
                {
                    public class AMEIRefETplusAuxiliary : ICloneable, IDomainClass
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
                        private ParametersIO _parametersIO;

                        public AMEIRefETplusAuxiliary()
                        {
                            _parametersIO = new ParametersIO(this);
                        }

                        public AMEIRefETplusAuxiliary(AMEIRefETplusAuxiliary toCopy, bool copyAll) // copy constructor 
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

                                public double stomata_resistance
    {
        get { return this._stomata_resistance; }
        set { this._stomata_resistance= value; } 
    }
                                public double declination
    {
        get { return this._declination; }
        set { this._declination= value; } 
    }
                                public double astronomic_daylength
    {
        get { return this._astronomic_daylength; }
        set { this._astronomic_daylength= value; } 
    }
                                public double effective_daylength
    {
        get { return this._effective_daylength; }
        set { this._effective_daylength= value; } 
    }
                                public double photoperiodic_daylength
    {
        get { return this._photoperiodic_daylength; }
        set { this._photoperiodic_daylength= value; } 
    }
                                public double actual_global_radiation
    {
        get { return this._actual_global_radiation; }
        set { this._actual_global_radiation= value; } 
    }
                                public double clear_day_radiation
    {
        get { return this._clear_day_radiation; }
        set { this._clear_day_radiation= value; } 
    }
                                public double overcast_day_radiation
    {
        get { return this._overcast_day_radiation; }
        set { this._overcast_day_radiation= value; } 
    }
                                public double phot_act_radiation_mean
    {
        get { return this._phot_act_radiation_mean; }
        set { this._phot_act_radiation_mean= value; } 
    }
                                public double reference_evapotranspiration
    {
        get { return this._reference_evapotranspiration; }
        set { this._reference_evapotranspiration= value; } 
    }
                                public double extraterrestrial_radiation
    {
        get { return this._extraterrestrial_radiation; }
        set { this._extraterrestrial_radiation= value; } 
    }
                                public double saturated_vapor_pressure
    {
        get { return this._saturated_vapor_pressure; }
        set { this._saturated_vapor_pressure= value; } 
    }
                                public double vapor_pressure
    {
        get { return this._vapor_pressure; }
        set { this._vapor_pressure= value; } 
    }
                                public double net_radiation
    {
        get { return this._net_radiation; }
        set { this._net_radiation= value; } 
    }
                                public double saturation_vapor_pressure_deficit
    {
        get { return this._saturation_vapor_pressure_deficit; }
        set { this._saturation_vapor_pressure_deficit= value; } 
    }

                                public string Description
                                {
                                    get { return "AMEIRefETplusAuxiliary of the component";}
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
                                     _stomata_resistance = default(double);
                                     _declination = default(double);
                                     _astronomic_daylength = default(double);
                                     _effective_daylength = default(double);
                                     _photoperiodic_daylength = default(double);
                                     _actual_global_radiation = default(double);
                                     _clear_day_radiation = default(double);
                                     _overcast_day_radiation = default(double);
                                     _phot_act_radiation_mean = default(double);
                                     _reference_evapotranspiration = default(double);
                                     _extraterrestrial_radiation = default(double);
                                     _saturated_vapor_pressure = default(double);
                                     _vapor_pressure = default(double);
                                     _net_radiation = default(double);
                                     _saturation_vapor_pressure_deficit = default(double);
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using CRA.ModelLayer.MetadataTypes;
using CRA.ModelLayer.Core;
using CRA.ModelLayer.Strategy;
using System.Reflection;
using VarInfo=CRA.ModelLayer.Core.VarInfo;
using Preconditions=CRA.ModelLayer.Core.Preconditions;
using CRA.AgroManagement;       

using SiriusQualityAMEIRefETplus.DomainClass;
namespace SiriusQualityAMEIRefETplus.Strategies
{
    public class AMEIRefETplusComponent : IStrategySiriusQualityAMEIRefETplus
    {
        public AMEIRefETplusComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_Radiation, "latitude");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_NetRadiation, "reference_albedo");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_NetRadiation, "height_nn");
            _parameters0_0.Add(v3);
            VarInfo v4 = new CompositeStrategyVarInfo(_ReferenceEvapotranspiration, "height_nn");
            _parameters0_0.Add(v4);
            VarInfo v5 = new CompositeStrategyVarInfo(_ReferenceEvapotranspiration, "latent_heat_of_vaporization");
            _parameters0_0.Add(v5);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd1.PropertyName = "global_radiation";
            pd1.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.global_radiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.global_radiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd2.PropertyName = "julian_day";
            pd2.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.julian_day).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.julian_day);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd3.PropertyName = "sunshine_hours";
            pd3.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.sunshine_hours).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.sunshine_hours);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd4.PropertyName = "max_air_temperature";
            pd4.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.max_air_temperature).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.max_air_temperature);
            _inputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd5.PropertyName = "min_air_temperature";
            pd5.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.min_air_temperature).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.min_air_temperature);
            _inputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd6.PropertyName = "relative_humidity";
            pd6.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.relative_humidity).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.relative_humidity);
            _inputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd7.PropertyName = "mean_air_temperature";
            pd7.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.mean_air_temperature).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.mean_air_temperature);
            _inputs0_0.Add(pd7);
            PropertyDescription pd8 = new PropertyDescription();
            pd8.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd8.PropertyName = "wind_speed";
            pd8.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed).ValueType.TypeForCurrentValue;
            pd8.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed);
            _inputs0_0.Add(pd8);
            PropertyDescription pd9 = new PropertyDescription();
            pd9.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous);
            pd9.PropertyName = "wind_speed_height";
            pd9.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed_height).ValueType.TypeForCurrentValue;
            pd9.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed_height);
            _inputs0_0.Add(pd9);
            PropertyDescription pd10 = new PropertyDescription();
            pd10.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd10.PropertyName = "stomata_resistance";
            pd10.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.stomata_resistance).ValueType.TypeForCurrentValue;
            pd10.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.stomata_resistance);
            _inputs0_0.Add(pd10);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd11 = new PropertyDescription();
            pd11.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd11.PropertyName = "declination";
            pd11.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.declination).ValueType.TypeForCurrentValue;
            pd11.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.declination);
            _outputs0_0.Add(pd11);
            PropertyDescription pd12 = new PropertyDescription();
            pd12.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd12.PropertyName = "astronomic_daylength";
            pd12.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.astronomic_daylength).ValueType.TypeForCurrentValue;
            pd12.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.astronomic_daylength);
            _outputs0_0.Add(pd12);
            PropertyDescription pd13 = new PropertyDescription();
            pd13.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd13.PropertyName = "effective_daylength";
            pd13.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.effective_daylength).ValueType.TypeForCurrentValue;
            pd13.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.effective_daylength);
            _outputs0_0.Add(pd13);
            PropertyDescription pd14 = new PropertyDescription();
            pd14.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd14.PropertyName = "photoperiodic_daylength";
            pd14.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.photoperiodic_daylength).ValueType.TypeForCurrentValue;
            pd14.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.photoperiodic_daylength);
            _outputs0_0.Add(pd14);
            PropertyDescription pd15 = new PropertyDescription();
            pd15.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd15.PropertyName = "actual_global_radiation";
            pd15.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.actual_global_radiation).ValueType.TypeForCurrentValue;
            pd15.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.actual_global_radiation);
            _outputs0_0.Add(pd15);
            PropertyDescription pd16 = new PropertyDescription();
            pd16.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd16.PropertyName = "clear_day_radiation";
            pd16.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.clear_day_radiation).ValueType.TypeForCurrentValue;
            pd16.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.clear_day_radiation);
            _outputs0_0.Add(pd16);
            PropertyDescription pd17 = new PropertyDescription();
            pd17.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd17.PropertyName = "overcast_day_radiation";
            pd17.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.overcast_day_radiation).ValueType.TypeForCurrentValue;
            pd17.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.overcast_day_radiation);
            _outputs0_0.Add(pd17);
            PropertyDescription pd18 = new PropertyDescription();
            pd18.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd18.PropertyName = "phot_act_radiation_mean";
            pd18.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.phot_act_radiation_mean).ValueType.TypeForCurrentValue;
            pd18.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.phot_act_radiation_mean);
            _outputs0_0.Add(pd18);
            PropertyDescription pd19 = new PropertyDescription();
            pd19.DomainClassType = typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary);
            pd19.PropertyName = "reference_evapotranspiration";
            pd19.PropertyType = (SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.reference_evapotranspiration).ValueType.TypeForCurrentValue;
            pd19.PropertyVarInfo =(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.reference_evapotranspiration);
            _outputs0_0.Add(pd19);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualityAMEIRefETplus.Strategies.Radiation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityAMEIRefETplus.Strategies.NetRadiation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityAMEIRefETplus.Strategies.SaturatedVaporPressure).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityAMEIRefETplus.Strategies.SaturationVaporPressureDeficit).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityAMEIRefETplus.Strategies.ReferenceEvapotranspiration).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "" ;}
        }

        public string URL
        {
            get { return "" ;}
        }

        public string Domain
        {
            get { return "";}
        }

        public string ModelType
        {
            get { return "";}
        }

        public bool IsContext
        {
            get { return false;}
        }

        public IList<int> TimeStep
        {
            get
            {
                IList<int> ts = new List<int>();
                return ts;
            }
        }

        private  PublisherData _pd;
        public PublisherData PublisherData
        {
            get { return _pd;} 
        }

        private  void SetPublisherData()
        {
            _pd = new CRA.ModelLayer.MetadataTypes.PublisherData();
            _pd.Add("Creator", "Claas Nendel (transcription into Crop2ML by Michael Berg-Mohnicke)");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "ZALF e.V. "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState), typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState), typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusRate), typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary), typeof(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous)};
        }

        public double latitude
        {
            get
            {
                 return _Radiation.latitude; 
            }
            set
            {
                _Radiation.latitude = value;
            }
        }
        public double reference_albedo
        {
            get
            {
                 return _NetRadiation.reference_albedo; 
            }
            set
            {
                _NetRadiation.reference_albedo = value;
            }
        }
        public double height_nn
        {
            get
            {
                 return _NetRadiation.height_nn; 
            }
            set
            {
                _NetRadiation.height_nn = value;
                _ReferenceEvapotranspiration.height_nn = value;
            }
        }
        public double latent_heat_of_vaporization
        {
            get
            {
                 return _ReferenceEvapotranspiration.latent_heat_of_vaporization; 
            }
            set
            {
                _ReferenceEvapotranspiration.latent_heat_of_vaporization = value;
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
            _Radiation.SetParametersDefaultValue();
            _NetRadiation.SetParametersDefaultValue();
            _SaturatedVaporPressure.SetParametersDefaultValue();
            _SaturationVaporPressureDeficit.SetParametersDefaultValue();
            _ReferenceEvapotranspiration.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latitudeVarInfo.Name = "latitude";
            latitudeVarInfo.Description = "latitude";
            latitudeVarInfo.MaxValue = 90;
            latitudeVarInfo.MinValue = -90;
            latitudeVarInfo.DefaultValue = 0;
            latitudeVarInfo.Units = "degree";
            latitudeVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            reference_albedoVarInfo.Name = "reference_albedo";
            reference_albedoVarInfo.Description = "reference albedo";
            reference_albedoVarInfo.MaxValue = 1;
            reference_albedoVarInfo.MinValue = 0;
            reference_albedoVarInfo.DefaultValue = 0;
            reference_albedoVarInfo.Units = "dimensionless";
            reference_albedoVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            height_nnVarInfo.Name = "height_nn";
            height_nnVarInfo.Description = "height above sea level";
            height_nnVarInfo.MaxValue = 9999;
            height_nnVarInfo.MinValue = -9999;
            height_nnVarInfo.DefaultValue = 0;
            height_nnVarInfo.Units = "m";
            height_nnVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            latent_heat_of_vaporizationVarInfo.Name = "latent_heat_of_vaporization";
            latent_heat_of_vaporizationVarInfo.Description = "latent heat of vaporization lambda (0: MONICA's constants, 0.408 = 1/2.45 and psychrometric constant 0.000665 * pressure)";
            latent_heat_of_vaporizationVarInfo.MaxValue = 10;
            latent_heat_of_vaporizationVarInfo.MinValue = 0;
            latent_heat_of_vaporizationVarInfo.DefaultValue = 0;
            latent_heat_of_vaporizationVarInfo.Units = "MJ/kg";
            latent_heat_of_vaporizationVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        public static VarInfo latitudeVarInfo
        {
            get { return SiriusQualityAMEIRefETplus.Strategies.Radiation.latitudeVarInfo;} 
        }

        public static VarInfo reference_albedoVarInfo
        {
            get { return SiriusQualityAMEIRefETplus.Strategies.NetRadiation.reference_albedoVarInfo;} 
        }

        public static VarInfo height_nnVarInfo
        {
            get { return SiriusQualityAMEIRefETplus.Strategies.NetRadiation.height_nnVarInfo;} 
        }

        public static VarInfo latent_heat_of_vaporizationVarInfo
        {
            get { return SiriusQualityAMEIRefETplus.Strategies.ReferenceEvapotranspiration.latent_heat_of_vaporizationVarInfo;} 
        }

        public string TestPostConditions(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s1,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusRate r,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary a,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.declination.CurrentValue=a.declination;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.astronomic_daylength.CurrentValue=a.astronomic_daylength;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.effective_daylength.CurrentValue=a.effective_daylength;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.photoperiodic_daylength.CurrentValue=a.photoperiodic_daylength;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.actual_global_radiation.CurrentValue=a.actual_global_radiation;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.clear_day_radiation.CurrentValue=a.clear_day_radiation;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.overcast_day_radiation.CurrentValue=a.overcast_day_radiation;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.phot_act_radiation_mean.CurrentValue=a.phot_act_radiation_mean;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.reference_evapotranspiration.CurrentValue=a.reference_evapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r15 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.declination);
                if(r15.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.declination.ValueType)){prc.AddCondition(r15);}
                RangeBasedCondition r16 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.astronomic_daylength);
                if(r16.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.astronomic_daylength.ValueType)){prc.AddCondition(r16);}
                RangeBasedCondition r17 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.effective_daylength);
                if(r17.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.effective_daylength.ValueType)){prc.AddCondition(r17);}
                RangeBasedCondition r18 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.photoperiodic_daylength);
                if(r18.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.photoperiodic_daylength.ValueType)){prc.AddCondition(r18);}
                RangeBasedCondition r19 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.actual_global_radiation);
                if(r19.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.actual_global_radiation.ValueType)){prc.AddCondition(r19);}
                RangeBasedCondition r20 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.clear_day_radiation);
                if(r20.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.clear_day_radiation.ValueType)){prc.AddCondition(r20);}
                RangeBasedCondition r21 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.overcast_day_radiation);
                if(r21.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.overcast_day_radiation.ValueType)){prc.AddCondition(r21);}
                RangeBasedCondition r22 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.phot_act_radiation_mean);
                if(r22.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.phot_act_radiation_mean.ValueType)){prc.AddCondition(r22);}
                RangeBasedCondition r23 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.reference_evapotranspiration);
                if(r23.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.reference_evapotranspiration.ValueType)){prc.AddCondition(r23);}

                string ret = "";
                ret += _Radiation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _NetRadiation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _SaturatedVaporPressure.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _SaturationVaporPressureDeficit.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _ReferenceEvapotranspiration.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.AMEIRefETplus, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s1,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusRate r,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary a,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.global_radiation.CurrentValue=ex.global_radiation;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.julian_day.CurrentValue=ex.julian_day;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.sunshine_hours.CurrentValue=ex.sunshine_hours;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.max_air_temperature.CurrentValue=ex.max_air_temperature;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.min_air_temperature.CurrentValue=ex.min_air_temperature;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.relative_humidity.CurrentValue=ex.relative_humidity;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.mean_air_temperature.CurrentValue=ex.mean_air_temperature;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed.CurrentValue=ex.wind_speed;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed_height.CurrentValue=ex.wind_speed_height;
                SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.stomata_resistance.CurrentValue=a.stomata_resistance;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.global_radiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.global_radiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.julian_day);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.julian_day.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.sunshine_hours);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.sunshine_hours.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.max_air_temperature);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.max_air_temperature.ValueType)){prc.AddCondition(r4);}
                RangeBasedCondition r5 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.min_air_temperature);
                if(r5.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.min_air_temperature.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.relative_humidity);
                if(r6.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.relative_humidity.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.mean_air_temperature);
                if(r7.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.mean_air_temperature.ValueType)){prc.AddCondition(r7);}
                RangeBasedCondition r8 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed);
                if(r8.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed.ValueType)){prc.AddCondition(r8);}
                RangeBasedCondition r9 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed_height);
                if(r9.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenousVarInfo.wind_speed_height.ValueType)){prc.AddCondition(r9);}
                RangeBasedCondition r10 = new RangeBasedCondition(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.stomata_resistance);
                if(r10.ApplicableVarInfoValueTypes.Contains( SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliaryVarInfo.stomata_resistance.ValueType)){prc.AddCondition(r10);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latitude")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("reference_albedo")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("height_nn")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latent_heat_of_vaporization")));
                string ret = "";
                ret += _Radiation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _NetRadiation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _SaturatedVaporPressure.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _SaturationVaporPressureDeficit.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                ret += _ReferenceEvapotranspiration.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityAMEIRefETplus.Strategies.AMEIRefETplus");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.AMEIRefETplus, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s1,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusRate r,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary a,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualityAMEIRefETplus, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s1,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusRate r,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary a,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        Radiation _Radiation = new Radiation();
        NetRadiation _NetRadiation = new NetRadiation();
        SaturatedVaporPressure _SaturatedVaporPressure = new SaturatedVaporPressure();
        SaturationVaporPressureDeficit _SaturationVaporPressureDeficit = new SaturationVaporPressureDeficit();
        ReferenceEvapotranspiration _ReferenceEvapotranspiration = new ReferenceEvapotranspiration();

        private void EstimateOfAssociatedClasses(SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusState s1,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusRate r,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusAuxiliary a,SiriusQualityAMEIRefETplus.DomainClass.AMEIRefETplusExogenous ex)
        {
            _Radiation.Estimate(s,s1, r, a, ex);
            _SaturatedVaporPressure.Estimate(s,s1, r, a, ex);
            _NetRadiation.Estimate(s,s1, r, a, ex);
            _SaturationVaporPressureDeficit.Estimate(s,s1, r, a, ex);
            _ReferenceEvapotranspiration.Estimate(s,s1, r, a, ex);
        }

        public AMEIRefETplusComponent(AMEIRefETplusComponent toCopy): this() // copy constructor 
        {
                latitude = toCopy.latitude;
                reference_albedo = toCopy.reference_albedo;
                height_nn = toCopy.height_nn;
                latent_heat_of_vaporization = toCopy.latent_heat_of_vaporization;
            }
        }
    }
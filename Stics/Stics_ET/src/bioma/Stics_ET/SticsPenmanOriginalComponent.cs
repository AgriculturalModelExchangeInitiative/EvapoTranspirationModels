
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

using SticsPenmanOriginal.DomainClass;
namespace SticsPenmanOriginal.Strategies
{
    public class SticsPenmanOriginalComponent : IStrategySticsPenmanOriginal
    {
        public SticsPenmanOriginalComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_PsychrometricConstant, "atmosphericPressure");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_LatentHeatOfVaporization, "prescribeLatentHeat");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_LatentHeatOfVaporization, "latentHeatPrescribed");
            _parameters0_0.Add(v3);
            VarInfo v4 = new CompositeStrategyVarInfo(_ExtraterrestrialRadiation, "latitude");
            _parameters0_0.Add(v4);
            VarInfo v5 = new CompositeStrategyVarInfo(_InsolationFraction, "angstromA");
            _parameters0_0.Add(v5);
            VarInfo v6 = new CompositeStrategyVarInfo(_InsolationFraction, "angstromB");
            _parameters0_0.Add(v6);
            VarInfo v7 = new CompositeStrategyVarInfo(_NetRadiation, "albedo");
            _parameters0_0.Add(v7);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous);
            pd2.PropertyName = "vapourPressure";
            pd2.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.vapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.vapourPressure);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous);
            pd3.PropertyName = "dayOfYear";
            pd3.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.dayOfYear).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.dayOfYear);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous);
            pd4.PropertyName = "globalRadiation";
            pd4.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.globalRadiation).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.globalRadiation);
            _inputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous);
            pd5.PropertyName = "windSpeed";
            pd5.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.windSpeed).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.windSpeed);
            _inputs0_0.Add(pd5);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd6.PropertyName = "psychrometricConstant";
            pd6.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd7.PropertyName = "latentHeat";
            pd7.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.latentHeat).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.latentHeat);
            _outputs0_0.Add(pd7);
            PropertyDescription pd8 = new PropertyDescription();
            pd8.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd8.PropertyName = "slopeVapourPressure";
            pd8.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd8.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.slopeVapourPressure);
            _outputs0_0.Add(pd8);
            PropertyDescription pd9 = new PropertyDescription();
            pd9.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd9.PropertyName = "saturationDeficit";
            pd9.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd9.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationDeficit);
            _outputs0_0.Add(pd9);
            PropertyDescription pd10 = new PropertyDescription();
            pd10.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd10.PropertyName = "saturationVapourPressure";
            pd10.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationVapourPressure).ValueType.TypeForCurrentValue;
            pd10.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationVapourPressure);
            _outputs0_0.Add(pd10);
            PropertyDescription pd11 = new PropertyDescription();
            pd11.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd11.PropertyName = "extraterrestrialRadiation";
            pd11.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.extraterrestrialRadiation).ValueType.TypeForCurrentValue;
            pd11.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.extraterrestrialRadiation);
            _outputs0_0.Add(pd11);
            PropertyDescription pd12 = new PropertyDescription();
            pd12.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd12.PropertyName = "solarDeclination";
            pd12.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.solarDeclination).ValueType.TypeForCurrentValue;
            pd12.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.solarDeclination);
            _outputs0_0.Add(pd12);
            PropertyDescription pd13 = new PropertyDescription();
            pd13.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd13.PropertyName = "insolationFraction";
            pd13.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.insolationFraction).ValueType.TypeForCurrentValue;
            pd13.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.insolationFraction);
            _outputs0_0.Add(pd13);
            PropertyDescription pd14 = new PropertyDescription();
            pd14.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd14.PropertyName = "netLongwaveRadiation";
            pd14.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netLongwaveRadiation).ValueType.TypeForCurrentValue;
            pd14.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netLongwaveRadiation);
            _outputs0_0.Add(pd14);
            PropertyDescription pd15 = new PropertyDescription();
            pd15.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary);
            pd15.PropertyName = "netRadiation";
            pd15.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd15.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netRadiation);
            _outputs0_0.Add(pd15);
            PropertyDescription pd16 = new PropertyDescription();
            pd16.DomainClassType = typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRate);
            pd16.PropertyName = "potentialEvapotranspiration";
            pd16.PropertyType = (SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd16.PropertyVarInfo =(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd16);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.PsychrometricConstant).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.LatentHeatOfVaporization).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.SlopeSaturationVapourPressure).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.SaturationVapourPressureDeficit).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.ExtraterrestrialRadiation).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.InsolationFraction).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.NetRadiation).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanOriginal.Strategies.PenmanPotentialET).FullName);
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
            _pd.Add("Creator", "Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "INRAE "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState), typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState), typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRate), typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary), typeof(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous)};
        }

        public double atmosphericPressure
        {
            get
            {
                 return _PsychrometricConstant.atmosphericPressure; 
            }
            set
            {
                _PsychrometricConstant.atmosphericPressure = value;
            }
        }
        public bool prescribeLatentHeat
        {
            get
            {
                 return _LatentHeatOfVaporization.prescribeLatentHeat; 
            }
            set
            {
                _LatentHeatOfVaporization.prescribeLatentHeat = value;
            }
        }
        public double latentHeatPrescribed
        {
            get
            {
                 return _LatentHeatOfVaporization.latentHeatPrescribed; 
            }
            set
            {
                _LatentHeatOfVaporization.latentHeatPrescribed = value;
            }
        }
        public double latitude
        {
            get
            {
                 return _ExtraterrestrialRadiation.latitude; 
            }
            set
            {
                _ExtraterrestrialRadiation.latitude = value;
            }
        }
        public double angstromA
        {
            get
            {
                 return _InsolationFraction.angstromA; 
            }
            set
            {
                _InsolationFraction.angstromA = value;
            }
        }
        public double angstromB
        {
            get
            {
                 return _InsolationFraction.angstromB; 
            }
            set
            {
                _InsolationFraction.angstromB = value;
            }
        }
        public double albedo
        {
            get
            {
                 return _NetRadiation.albedo; 
            }
            set
            {
                _NetRadiation.albedo = value;
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
            _PsychrometricConstant.SetParametersDefaultValue();
            _LatentHeatOfVaporization.SetParametersDefaultValue();
            _SlopeSaturationVapourPressure.SetParametersDefaultValue();
            _SaturationVapourPressureDeficit.SetParametersDefaultValue();
            _ExtraterrestrialRadiation.SetParametersDefaultValue();
            _InsolationFraction.SetParametersDefaultValue();
            _NetRadiation.SetParametersDefaultValue();
            _PenmanPotentialET.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            atmosphericPressureVarInfo.Name = "atmosphericPressure";
            atmosphericPressureVarInfo.Description = "atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm";
            atmosphericPressureVarInfo.MaxValue = 1100;
            atmosphericPressureVarInfo.MinValue = 500;
            atmosphericPressureVarInfo.DefaultValue = 1000.0;
            atmosphericPressureVarInfo.Units = "mbar";
            atmosphericPressureVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            prescribeLatentHeatVarInfo.Name = "prescribeLatentHeat";
            prescribeLatentHeatVarInfo.Description = "true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does";
            prescribeLatentHeatVarInfo.MaxValue = -1D;
            prescribeLatentHeatVarInfo.MinValue = -1D;
            prescribeLatentHeatVarInfo.DefaultValue = -1D;
            prescribeLatentHeatVarInfo.Units = "";
            prescribeLatentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Boolean");

            latentHeatPrescribedVarInfo.Name = "latentHeatPrescribed";
            latentHeatPrescribedVarInfo.Description = "latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43";
            latentHeatPrescribedVarInfo.MaxValue = 3;
            latentHeatPrescribedVarInfo.MinValue = 2;
            latentHeatPrescribedVarInfo.DefaultValue = 2.45;
            latentHeatPrescribedVarInfo.Units = "MJ kg-1";
            latentHeatPrescribedVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            latitudeVarInfo.Name = "latitude";
            latitudeVarInfo.Description = "latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT";
            latitudeVarInfo.MaxValue = 90;
            latitudeVarInfo.MinValue = -90;
            latitudeVarInfo.DefaultValue = 29.652;
            latitudeVarInfo.Units = "degree";
            latitudeVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            angstromAVarInfo.Name = "angstromA";
            angstromAVarInfo.Description = "offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90";
            angstromAVarInfo.MaxValue = 1;
            angstromAVarInfo.MinValue = 0;
            angstromAVarInfo.DefaultValue = 0.18;
            angstromAVarInfo.Units = "";
            angstromAVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            angstromBVarInfo.Name = "angstromB";
            angstromBVarInfo.Description = "slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90";
            angstromBVarInfo.MaxValue = 1;
            angstromBVarInfo.MinValue = 0;
            angstromBVarInfo.DefaultValue = 0.62;
            angstromBVarInfo.Units = "";
            angstromBVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            albedoVarInfo.Name = "albedo";
            albedoVarInfo.Description = "surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23";
            albedoVarInfo.MaxValue = 1;
            albedoVarInfo.MinValue = 0;
            albedoVarInfo.DefaultValue = 0.2;
            albedoVarInfo.Units = "";
            albedoVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        public static VarInfo atmosphericPressureVarInfo
        {
            get { return SticsPenmanOriginal.Strategies.PsychrometricConstant.atmosphericPressureVarInfo;} 
        }

        public static VarInfo prescribeLatentHeatVarInfo
        {
            get { return SticsPenmanOriginal.Strategies.LatentHeatOfVaporization.prescribeLatentHeatVarInfo;} 
        }

        public static VarInfo latentHeatPrescribedVarInfo
        {
            get { return SticsPenmanOriginal.Strategies.LatentHeatOfVaporization.latentHeatPrescribedVarInfo;} 
        }

        public static VarInfo latitudeVarInfo
        {
            get { return SticsPenmanOriginal.Strategies.ExtraterrestrialRadiation.latitudeVarInfo;} 
        }

        public static VarInfo angstromAVarInfo
        {
            get { return SticsPenmanOriginal.Strategies.InsolationFraction.angstromAVarInfo;} 
        }

        public static VarInfo angstromBVarInfo
        {
            get { return SticsPenmanOriginal.Strategies.InsolationFraction.angstromBVarInfo;} 
        }

        public static VarInfo albedoVarInfo
        {
            get { return SticsPenmanOriginal.Strategies.NetRadiation.albedoVarInfo;} 
        }

        public string TestPostConditions(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s1,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRate r,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary a,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.latentHeat.CurrentValue=a.latentHeat;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationVapourPressure.CurrentValue=a.saturationVapourPressure;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.extraterrestrialRadiation.CurrentValue=a.extraterrestrialRadiation;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.solarDeclination.CurrentValue=a.solarDeclination;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.insolationFraction.CurrentValue=a.insolationFraction;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netLongwaveRadiation.CurrentValue=a.netLongwaveRadiation;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r13 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.psychrometricConstant);
                if(r13.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r13);}
                RangeBasedCondition r14 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.latentHeat);
                if(r14.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.latentHeat.ValueType)){prc.AddCondition(r14);}
                RangeBasedCondition r15 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.slopeVapourPressure);
                if(r15.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r15);}
                RangeBasedCondition r16 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationDeficit);
                if(r16.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r16);}
                RangeBasedCondition r17 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationVapourPressure);
                if(r17.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.saturationVapourPressure.ValueType)){prc.AddCondition(r17);}
                RangeBasedCondition r18 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.extraterrestrialRadiation);
                if(r18.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.extraterrestrialRadiation.ValueType)){prc.AddCondition(r18);}
                RangeBasedCondition r19 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.solarDeclination);
                if(r19.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.solarDeclination.ValueType)){prc.AddCondition(r19);}
                RangeBasedCondition r20 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.insolationFraction);
                if(r20.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.insolationFraction.ValueType)){prc.AddCondition(r20);}
                RangeBasedCondition r21 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netLongwaveRadiation);
                if(r21.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netLongwaveRadiation.ValueType)){prc.AddCondition(r21);}
                RangeBasedCondition r22 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netRadiation);
                if(r22.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r22);}
                RangeBasedCondition r23 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRateVarInfo.potentialEvapotranspiration);
                if(r23.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r23);}

                string ret = "";
                ret += _PsychrometricConstant.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _LatentHeatOfVaporization.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _SlopeSaturationVapourPressure.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _SaturationVapourPressureDeficit.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _ExtraterrestrialRadiation.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _InsolationFraction.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _NetRadiation.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _PenmanPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component .SticsPenmanOriginal, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s1,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRate r,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary a,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.vapourPressure.CurrentValue=ex.vapourPressure;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.dayOfYear.CurrentValue=ex.dayOfYear;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.globalRadiation.CurrentValue=ex.globalRadiation;
                SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.windSpeed.CurrentValue=ex.windSpeed;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.vapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.vapourPressure.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.dayOfYear);
                if(r3.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.dayOfYear.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.globalRadiation);
                if(r4.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.globalRadiation.ValueType)){prc.AddCondition(r4);}
                RangeBasedCondition r5 = new RangeBasedCondition(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.windSpeed);
                if(r5.ApplicableVarInfoValueTypes.Contains( SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenousVarInfo.windSpeed.ValueType)){prc.AddCondition(r5);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("atmosphericPressure")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("prescribeLatentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeatPrescribed")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latitude")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromA")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromB")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("albedo")));
                string ret = "";
                ret += _PsychrometricConstant.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _LatentHeatOfVaporization.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _SlopeSaturationVapourPressure.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _SaturationVapourPressureDeficit.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _ExtraterrestrialRadiation.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _InsolationFraction.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _NetRadiation.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                ret += _PenmanPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanOriginal.Strategies.SticsPenmanOriginal");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component .SticsPenmanOriginal, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s1,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRate r,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary a,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPenmanOriginal, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s1,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRate r,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary a,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
        LatentHeatOfVaporization _LatentHeatOfVaporization = new LatentHeatOfVaporization();
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
        SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
        ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
        InsolationFraction _InsolationFraction = new InsolationFraction();
        NetRadiation _NetRadiation = new NetRadiation();
        PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

        private void EstimateOfAssociatedClasses(SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalState s1,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalRate r,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalAuxiliary a,SticsPenmanOriginal.DomainClass.SticsPenmanOriginalExogenous ex)
        {
            _PsychrometricConstant.Estimate(s,s1, r, a, ex);
            _LatentHeatOfVaporization.Estimate(s,s1, r, a, ex);
            _SlopeSaturationVapourPressure.Estimate(s,s1, r, a, ex);
            _SaturationVapourPressureDeficit.Estimate(s,s1, r, a, ex);
            _ExtraterrestrialRadiation.Estimate(s,s1, r, a, ex);
            _InsolationFraction.Estimate(s,s1, r, a, ex);
            _NetRadiation.Estimate(s,s1, r, a, ex);
            _PenmanPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPenmanOriginalComponent(SticsPenmanOriginalComponent toCopy): this() // copy constructor 
        {
                atmosphericPressure = toCopy.atmosphericPressure;
                prescribeLatentHeat = toCopy.prescribeLatentHeat;
                latentHeatPrescribed = toCopy.latentHeatPrescribed;
                latitude = toCopy.latitude;
                angstromA = toCopy.angstromA;
                angstromB = toCopy.angstromB;
                albedo = toCopy.albedo;
            }
        }
    }
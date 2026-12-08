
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

using SiriusQualitySticsPenman.DomainClass;
namespace SiriusQualitySticsPenman.Strategies
{
    public class SticsPenmanComponent : IStrategySiriusQualitySticsPenman
    {
        public SticsPenmanComponent()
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
            pd1.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd2.PropertyName = "vapourPressure";
            pd2.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd3.PropertyName = "dayOfYear";
            pd3.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.dayOfYear).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.dayOfYear);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd4.PropertyName = "globalRadiation";
            pd4.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation);
            _inputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd5.PropertyName = "windSpeed";
            pd5.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed);
            _inputs0_0.Add(pd5);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd6.PropertyName = "psychrometricConstant";
            pd6.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd7.PropertyName = "slopeVapourPressure";
            pd7.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure);
            _outputs0_0.Add(pd7);
            PropertyDescription pd8 = new PropertyDescription();
            pd8.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd8.PropertyName = "saturationDeficit";
            pd8.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd8.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
            _outputs0_0.Add(pd8);
            PropertyDescription pd9 = new PropertyDescription();
            pd9.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd9.PropertyName = "saturationVapourPressure";
            pd9.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure).ValueType.TypeForCurrentValue;
            pd9.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure);
            _outputs0_0.Add(pd9);
            PropertyDescription pd10 = new PropertyDescription();
            pd10.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd10.PropertyName = "latentHeat";
            pd10.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat).ValueType.TypeForCurrentValue;
            pd10.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat);
            _outputs0_0.Add(pd10);
            PropertyDescription pd11 = new PropertyDescription();
            pd11.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd11.PropertyName = "extraterrestrialRadiation";
            pd11.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation).ValueType.TypeForCurrentValue;
            pd11.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation);
            _outputs0_0.Add(pd11);
            PropertyDescription pd12 = new PropertyDescription();
            pd12.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd12.PropertyName = "solarDeclination";
            pd12.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination).ValueType.TypeForCurrentValue;
            pd12.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination);
            _outputs0_0.Add(pd12);
            PropertyDescription pd13 = new PropertyDescription();
            pd13.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd13.PropertyName = "insolationFraction";
            pd13.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction).ValueType.TypeForCurrentValue;
            pd13.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction);
            _outputs0_0.Add(pd13);
            PropertyDescription pd14 = new PropertyDescription();
            pd14.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd14.PropertyName = "netLongwaveRadiation";
            pd14.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation).ValueType.TypeForCurrentValue;
            pd14.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation);
            _outputs0_0.Add(pd14);
            PropertyDescription pd15 = new PropertyDescription();
            pd15.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd15.PropertyName = "netRadiation";
            pd15.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd15.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
            _outputs0_0.Add(pd15);
            PropertyDescription pd16 = new PropertyDescription();
            pd16.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanRate);
            pd16.PropertyName = "potentialEvapotranspiration";
            pd16.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd16.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd16);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.PsychrometricConstant).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.SlopeSaturationVapourPressure).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.SaturationVapourPressureDeficit).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.LatentHeatOfVaporization).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.ExtraterrestrialRadiation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.InsolationFraction).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.NetRadiation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.PenmanPotentialET).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "Potential evapotranspiration after Penman (1948) as implemented in STICS (station parameter P_codeetp = 2), with Brunt-type net longwave radiation. AgMIP Wheat ET study 2 module code STPXXX. This is a potential ET, not a reference-crop ET0: no plant height, LAI or canopy resistance enters it. Twelve inputs: dayOfYear, meanTemperature (degC), vapourPressure (mbar), globalRadiation (MJ m-2 d-1) and windSpeed (m s-1) daily; latitude (degree), atmosphericPressure (mbar), albedo, angstromA, angstromB, prescribeLatentHeat and latentHeatPrescribed (MJ kg-1) as parameters. The wind speed is used as given, at whatever height it was measured; STICS applies no height correction in this path. Eleven outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, saturationDeficit, saturationVapourPressure, latentHeat, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition." ;}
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
            return new List<Type>() {  typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanState), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanState), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanRate), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous)};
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
            _SlopeSaturationVapourPressure.SetParametersDefaultValue();
            _SaturationVapourPressureDeficit.SetParametersDefaultValue();
            _LatentHeatOfVaporization.SetParametersDefaultValue();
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
            get { return SiriusQualitySticsPenman.Strategies.PsychrometricConstant.atmosphericPressureVarInfo;} 
        }

        public static VarInfo prescribeLatentHeatVarInfo
        {
            get { return SiriusQualitySticsPenman.Strategies.LatentHeatOfVaporization.prescribeLatentHeatVarInfo;} 
        }

        public static VarInfo latentHeatPrescribedVarInfo
        {
            get { return SiriusQualitySticsPenman.Strategies.LatentHeatOfVaporization.latentHeatPrescribedVarInfo;} 
        }

        public static VarInfo latitudeVarInfo
        {
            get { return SiriusQualitySticsPenman.Strategies.ExtraterrestrialRadiation.latitudeVarInfo;} 
        }

        public static VarInfo angstromAVarInfo
        {
            get { return SiriusQualitySticsPenman.Strategies.InsolationFraction.angstromAVarInfo;} 
        }

        public static VarInfo angstromBVarInfo
        {
            get { return SiriusQualitySticsPenman.Strategies.InsolationFraction.angstromBVarInfo;} 
        }

        public static VarInfo albedoVarInfo
        {
            get { return SiriusQualitySticsPenman.Strategies.NetRadiation.albedoVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure.CurrentValue=a.saturationVapourPressure;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat.CurrentValue=a.latentHeat;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation.CurrentValue=a.extraterrestrialRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination.CurrentValue=a.solarDeclination;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction.CurrentValue=a.insolationFraction;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation.CurrentValue=a.netLongwaveRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r13 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant);
                if(r13.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r13);}
                RangeBasedCondition r14 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure);
                if(r14.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r14);}
                RangeBasedCondition r15 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
                if(r15.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r15);}
                RangeBasedCondition r16 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure);
                if(r16.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure.ValueType)){prc.AddCondition(r16);}
                RangeBasedCondition r17 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat);
                if(r17.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat.ValueType)){prc.AddCondition(r17);}
                RangeBasedCondition r18 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation);
                if(r18.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation.ValueType)){prc.AddCondition(r18);}
                RangeBasedCondition r19 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination);
                if(r19.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination.ValueType)){prc.AddCondition(r19);}
                RangeBasedCondition r20 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction);
                if(r20.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction.ValueType)){prc.AddCondition(r20);}
                RangeBasedCondition r21 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation);
                if(r21.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation.ValueType)){prc.AddCondition(r21);}
                RangeBasedCondition r22 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
                if(r22.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r22);}
                RangeBasedCondition r23 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration);
                if(r23.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r23);}

                string ret = "";
                ret += _PsychrometricConstant.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _SlopeSaturationVapourPressure.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _SaturationVapourPressureDeficit.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _LatentHeatOfVaporization.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _ExtraterrestrialRadiation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _InsolationFraction.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _NetRadiation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _PenmanPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPenman, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure.CurrentValue=ex.vapourPressure;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.dayOfYear.CurrentValue=ex.dayOfYear;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation.CurrentValue=ex.globalRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed.CurrentValue=ex.windSpeed;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.dayOfYear);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.dayOfYear.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation.ValueType)){prc.AddCondition(r4);}
                RangeBasedCondition r5 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed);
                if(r5.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed.ValueType)){prc.AddCondition(r5);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("atmosphericPressure")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("prescribeLatentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeatPrescribed")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latitude")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromA")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromB")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("albedo")));
                string ret = "";
                ret += _PsychrometricConstant.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _SlopeSaturationVapourPressure.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _SaturationVapourPressureDeficit.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _LatentHeatOfVaporization.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _ExtraterrestrialRadiation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _InsolationFraction.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _NetRadiation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _PenmanPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPenman, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPenman, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
        SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
        LatentHeatOfVaporization _LatentHeatOfVaporization = new LatentHeatOfVaporization();
        ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
        InsolationFraction _InsolationFraction = new InsolationFraction();
        NetRadiation _NetRadiation = new NetRadiation();
        PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

        private void EstimateOfAssociatedClasses(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex)
        {
            _PsychrometricConstant.Estimate(s,s1, r, a, ex);
            _SlopeSaturationVapourPressure.Estimate(s,s1, r, a, ex);
            _SaturationVapourPressureDeficit.Estimate(s,s1, r, a, ex);
            _LatentHeatOfVaporization.Estimate(s,s1, r, a, ex);
            _ExtraterrestrialRadiation.Estimate(s,s1, r, a, ex);
            _InsolationFraction.Estimate(s,s1, r, a, ex);
            _NetRadiation.Estimate(s,s1, r, a, ex);
            _PenmanPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPenmanComponent(SticsPenmanComponent toCopy): this() // copy constructor 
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
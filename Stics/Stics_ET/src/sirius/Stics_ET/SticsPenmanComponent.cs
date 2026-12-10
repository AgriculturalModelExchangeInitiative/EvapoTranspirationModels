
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
            VarInfo v1 = new CompositeStrategyVarInfo(_PsychrometricConstantFromLatentHeat, "latentHeat");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_PenmanPotentialET, "latentHeat");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_ExtraterrestrialRadiation, "latitude");
            _parameters0_0.Add(v3);
            VarInfo v4 = new CompositeStrategyVarInfo(_InsolationFraction, "angstromA");
            _parameters0_0.Add(v4);
            VarInfo v5 = new CompositeStrategyVarInfo(_InsolationFraction, "angstromB");
            _parameters0_0.Add(v5);
            VarInfo v6 = new CompositeStrategyVarInfo(_NetRadiation, "albedo");
            _parameters0_0.Add(v6);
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
            pd6.PropertyName = "slopeVapourPressure";
            pd6.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure);
            _outputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd7.PropertyName = "saturationDeficit";
            pd7.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
            _outputs0_0.Add(pd7);
            PropertyDescription pd8 = new PropertyDescription();
            pd8.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd8.PropertyName = "saturationVapourPressure";
            pd8.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure).ValueType.TypeForCurrentValue;
            pd8.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure);
            _outputs0_0.Add(pd8);
            PropertyDescription pd9 = new PropertyDescription();
            pd9.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd9.PropertyName = "psychrometricConstant";
            pd9.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd9.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd9);
            PropertyDescription pd10 = new PropertyDescription();
            pd10.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd10.PropertyName = "extraterrestrialRadiation";
            pd10.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation).ValueType.TypeForCurrentValue;
            pd10.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation);
            _outputs0_0.Add(pd10);
            PropertyDescription pd11 = new PropertyDescription();
            pd11.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd11.PropertyName = "solarDeclination";
            pd11.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination).ValueType.TypeForCurrentValue;
            pd11.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination);
            _outputs0_0.Add(pd11);
            PropertyDescription pd12 = new PropertyDescription();
            pd12.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd12.PropertyName = "insolationFraction";
            pd12.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction).ValueType.TypeForCurrentValue;
            pd12.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction);
            _outputs0_0.Add(pd12);
            PropertyDescription pd13 = new PropertyDescription();
            pd13.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd13.PropertyName = "netLongwaveRadiation";
            pd13.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation).ValueType.TypeForCurrentValue;
            pd13.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation);
            _outputs0_0.Add(pd13);
            PropertyDescription pd14 = new PropertyDescription();
            pd14.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd14.PropertyName = "netRadiation";
            pd14.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd14.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
            _outputs0_0.Add(pd14);
            PropertyDescription pd15 = new PropertyDescription();
            pd15.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanRate);
            pd15.PropertyName = "potentialEvapotranspiration";
            pd15.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd15.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd15);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.SlopeSaturationVapourPressure).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.SaturationVapourPressureDeficit).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenman.Strategies.PsychrometricConstantFromLatentHeat).FullName);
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
            get { return "Potential evapotranspiration after Penman (1948) as implemented in STICS (station parameter P_codeetp = 2), with Brunt-type net longwave radiation. AgMIP Wheat ET study 2 module code STPXXX. This is what the STICS book calls a reference potential evapotranspiration: a potential ET for a reference canopy, that canopy being standard well-watered grass, with the surface fixed inside the equations through a hard-coded albedo and coefficients calibrated for it. The crop is introduced afterwards by the crop-coefficient approach of Brisson (1992): ketp.f90 l. 73-78 computes eo = tetp * P_kmax, P_kmax being the maximum crop coefficient relative to that reference. It is the FAO Kc approach with Penman (1948) as the reference, not the FAO-56 Penman-Monteith grass ET0, which specifies another surface (albedo 0.23, height 0.12 m, surface resistance 70 s m-1) that this formulation does not reach, having no surface resistance. Plant height, LAI and canopy resistance are therefore not inputs, which is why the AgMIP ET2 factors PHTD and LAID cannot act on this module. Ten inputs: dayOfYear, meanTemperature (degC), vapourPressure (mbar), globalRadiation (MJ m-2 d-1) and windSpeed (m s-1) daily; latitude (degree), albedo, angstromA, angstromB and latentHeat (MJ kg-1) as parameters. The latent heat and the psychrometric constant are both fixed by the protocol rather than computed, so this composition is STICS Penman as AgMIP ET2 parameterises it and not STICS Penman as a STICS run would execute it. latentHeat is an input, one of the three lambda levels, and PsychrometricConstantFromLatentHeat turns it into the gamma the protocol pairs with that level. Two STICS steps are therefore absent: LatentHeatOfVaporization, which derives the latent heat from air temperature and so would make it vary daily, and PsychrometricConstant, which derives gamma from the station pressure with a 0.65 that already lumps in a fixed latent heat and so cannot follow a varying lambda. Both units remain in the package and are called by SticsPenmanOriginal, which is this same chain as a STICS run executes it. The atmospheric pressure is not an input for the same reason: nothing downstream would use it. The wind speed is used as given, at whatever height it was measured; STICS applies no height correction in this path. Ten outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, saturationDeficit, saturationVapourPressure, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition." ;}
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

        public double latentHeat
        {
            get
            {
                 return _PsychrometricConstantFromLatentHeat.latentHeat; 
            }
            set
            {
                _PsychrometricConstantFromLatentHeat.latentHeat = value;
                _PenmanPotentialET.latentHeat = value;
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
            _SlopeSaturationVapourPressure.SetParametersDefaultValue();
            _SaturationVapourPressureDeficit.SetParametersDefaultValue();
            _PsychrometricConstantFromLatentHeat.SetParametersDefaultValue();
            _ExtraterrestrialRadiation.SetParametersDefaultValue();
            _InsolationFraction.SetParametersDefaultValue();
            _NetRadiation.SetParametersDefaultValue();
            _PenmanPotentialET.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latentHeatVarInfo.Name = "latentHeat";
            latentHeatVarInfo.Description = "latent heat of vaporisation; one of the three AgMIP ET2 treatment levels";
            latentHeatVarInfo.MaxValue = 3.0;
            latentHeatVarInfo.MinValue = 2.0;
            latentHeatVarInfo.DefaultValue = 2.45;
            latentHeatVarInfo.Units = "MJ kg-1";
            latentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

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

        public static VarInfo latentHeatVarInfo
        {
            get { return SiriusQualitySticsPenman.Strategies.PsychrometricConstantFromLatentHeat.latentHeatVarInfo;} 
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
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure.CurrentValue=a.saturationVapourPressure;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation.CurrentValue=a.extraterrestrialRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination.CurrentValue=a.solarDeclination;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction.CurrentValue=a.insolationFraction;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation.CurrentValue=a.netLongwaveRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r11 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure);
                if(r11.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r11);}
                RangeBasedCondition r12 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
                if(r12.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r12);}
                RangeBasedCondition r13 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure);
                if(r13.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure.ValueType)){prc.AddCondition(r13);}
                RangeBasedCondition r14 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant);
                if(r14.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r14);}
                RangeBasedCondition r15 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation);
                if(r15.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.extraterrestrialRadiation.ValueType)){prc.AddCondition(r15);}
                RangeBasedCondition r16 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination);
                if(r16.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.solarDeclination.ValueType)){prc.AddCondition(r16);}
                RangeBasedCondition r17 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction);
                if(r17.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction.ValueType)){prc.AddCondition(r17);}
                RangeBasedCondition r18 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation);
                if(r18.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation.ValueType)){prc.AddCondition(r18);}
                RangeBasedCondition r19 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
                if(r19.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r19);}
                RangeBasedCondition r20 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration);
                if(r20.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r20);}

                string ret = "";
                ret += _SlopeSaturationVapourPressure.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _SaturationVapourPressureDeficit.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _PsychrometricConstantFromLatentHeat.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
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

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latitude")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromA")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromB")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("albedo")));
                string ret = "";
                ret += _SlopeSaturationVapourPressure.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _SaturationVapourPressureDeficit.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
                ret += _PsychrometricConstantFromLatentHeat.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenman.Strategies.SticsPenman");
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
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
        SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
        ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
        InsolationFraction _InsolationFraction = new InsolationFraction();
        NetRadiation _NetRadiation = new NetRadiation();
        PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

        private void EstimateOfAssociatedClasses(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex)
        {
            _SlopeSaturationVapourPressure.Estimate(s,s1, r, a, ex);
            _SaturationVapourPressureDeficit.Estimate(s,s1, r, a, ex);
            _PsychrometricConstantFromLatentHeat.Estimate(s,s1, r, a, ex);
            _ExtraterrestrialRadiation.Estimate(s,s1, r, a, ex);
            _InsolationFraction.Estimate(s,s1, r, a, ex);
            _NetRadiation.Estimate(s,s1, r, a, ex);
            _PenmanPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPenmanComponent(SticsPenmanComponent toCopy): this() // copy constructor 
        {
                latentHeat = toCopy.latentHeat;
                latitude = toCopy.latitude;
                angstromA = toCopy.angstromA;
                angstromB = toCopy.angstromB;
                albedo = toCopy.albedo;
            }
        }
    }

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

using SiriusQualitySticsPriestleyTaylorOriginal.DomainClass;
namespace SiriusQualitySticsPriestleyTaylorOriginal.Strategies
{
    public class SticsPriestleyTaylorOriginalComponent : IStrategySiriusQualitySticsPriestleyTaylorOriginal
    {
        public SticsPriestleyTaylorOriginalComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_PsychrometricConstant, "atmosphericPressure");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "albedo");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "latentHeat");
            _parameters0_0.Add(v3);
            VarInfo v4 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "transmissionCoefficient");
            _parameters0_0.Add(v4);
            VarInfo v5 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "netLongwaveConstant");
            _parameters0_0.Add(v5);
            VarInfo v6 = new CompositeStrategyVarInfo(_PriestleyTaylorPotentialET, "alphaPT");
            _parameters0_0.Add(v6);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous);
            pd2.PropertyName = "globalRadiation";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.globalRadiation).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.globalRadiation);
            _inputs0_0.Add(pd2);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary);
            pd3.PropertyName = "psychrometricConstant";
            pd3.PropertyType = (SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary);
            pd4.PropertyName = "slopeVapourPressure";
            pd4.PropertyType = (SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.slopeVapourPressure);
            _outputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary);
            pd5.PropertyName = "netRadiationEquivalentEvaporation";
            pd5.PropertyType = (SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.netRadiationEquivalentEvaporation).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
            _outputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary);
            pd6.PropertyName = "equilibriumEvaporation";
            pd6.PropertyType = (SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.equilibriumEvaporation);
            _outputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRate);
            pd7.PropertyName = "potentialEvapotranspiration";
            pd7.PropertyType = (SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd7);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorOriginal.Strategies.PsychrometricConstant).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SlopeSaturationVapourPressure).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorOriginal.Strategies.NetRadiationEquilibrium).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorOriginal.Strategies.EquilibriumEvaporation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorOriginal.Strategies.PriestleyTaylorPotentialET).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "Potential evapotranspiration after Priestley and Taylor exactly as STICS computes it (station parameter P_codeetp = 4). This composition is the counterpart of SticsPriestleyTaylor: same units, same formulas, but the psychrometric constant is computed rather than imposed. PsychrometricConstant derives gamma from the station pressure as calceeq.f90 l. 26 does, gamma = 0.65 * P_patm / 1000, instead of being paired with a prescribed lambda as the AgMIP Wheat ET2 protocol requires. Use SticsPriestleyTaylor for the AgMIP ET2 exercise and this composition to reproduce a STICS simulation. The latent heat is NOT computed here, and LatentHeatOfVaporization is not called: calceeq.f90 l. 35 fixes it at 2.5 MJ kg-1 inside the net radiation, so latentHeat stays an input with 2.5 as its default. albedo is hard-coded to 0.20 at l. 29, under a comment reading P_albedo although no parameter is read; transmissionCoefficient 0.72 and netLongwaveConstant 0.9504 come from the Antonioletti and Brisson relationship at l. 35 and are not STICS parameters either. All four are inputs here, with the STICS values as defaults, because the units are shared with SticsPriestleyTaylor. Note that calceeq.f90 computes the net radiation as a water depth in mm while its comment gives MJ m-2, and that its local delt, labelled a saturation deficit, is in fact the slope of the saturation vapour pressure curve. Five outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, netRadiationEquivalentEvaporation, equilibriumEvaporation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition." ;}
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
            return new List<Type>() {  typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState), typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState), typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRate), typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary), typeof(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous)};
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
        public double albedo
        {
            get
            {
                 return _NetRadiationEquilibrium.albedo; 
            }
            set
            {
                _NetRadiationEquilibrium.albedo = value;
            }
        }
        public double latentHeat
        {
            get
            {
                 return _NetRadiationEquilibrium.latentHeat; 
            }
            set
            {
                _NetRadiationEquilibrium.latentHeat = value;
            }
        }
        public double transmissionCoefficient
        {
            get
            {
                 return _NetRadiationEquilibrium.transmissionCoefficient; 
            }
            set
            {
                _NetRadiationEquilibrium.transmissionCoefficient = value;
            }
        }
        public double netLongwaveConstant
        {
            get
            {
                 return _NetRadiationEquilibrium.netLongwaveConstant; 
            }
            set
            {
                _NetRadiationEquilibrium.netLongwaveConstant = value;
            }
        }
        public double alphaPT
        {
            get
            {
                 return _PriestleyTaylorPotentialET.alphaPT; 
            }
            set
            {
                _PriestleyTaylorPotentialET.alphaPT = value;
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
            _PsychrometricConstant.SetParametersDefaultValue();
            _SlopeSaturationVapourPressure.SetParametersDefaultValue();
            _NetRadiationEquilibrium.SetParametersDefaultValue();
            _EquilibriumEvaporation.SetParametersDefaultValue();
            _PriestleyTaylorPotentialET.SetParametersDefaultValue();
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

            albedoVarInfo.Name = "albedo";
            albedoVarInfo.Description = "surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23";
            albedoVarInfo.MaxValue = 1;
            albedoVarInfo.MinValue = 0;
            albedoVarInfo.DefaultValue = 0.20;
            albedoVarInfo.Units = "";
            albedoVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            latentHeatVarInfo.Name = "latentHeat";
            latentHeatVarInfo.Description = "latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43";
            latentHeatVarInfo.MaxValue = 3;
            latentHeatVarInfo.MinValue = 2;
            latentHeatVarInfo.DefaultValue = 2.5;
            latentHeatVarInfo.Units = "MJ kg-1";
            latentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            transmissionCoefficientVarInfo.Name = "transmissionCoefficient";
            transmissionCoefficientVarInfo.Description = "shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter";
            transmissionCoefficientVarInfo.MaxValue = 1;
            transmissionCoefficientVarInfo.MinValue = 0;
            transmissionCoefficientVarInfo.DefaultValue = 0.72;
            transmissionCoefficientVarInfo.Units = "";
            transmissionCoefficientVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            netLongwaveConstantVarInfo.Name = "netLongwaveConstant";
            netLongwaveConstantVarInfo.Description = "constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter";
            netLongwaveConstantVarInfo.MaxValue = 10;
            netLongwaveConstantVarInfo.MinValue = 0;
            netLongwaveConstantVarInfo.DefaultValue = 0.9504;
            netLongwaveConstantVarInfo.Units = "MJ m-2 d-1";
            netLongwaveConstantVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            alphaPTVarInfo.Name = "alphaPT";
            alphaPTVarInfo.Description = "Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40";
            alphaPTVarInfo.MaxValue = 3;
            alphaPTVarInfo.MinValue = 0;
            alphaPTVarInfo.DefaultValue = 1.26;
            alphaPTVarInfo.Units = "";
            alphaPTVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        public static VarInfo atmosphericPressureVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylorOriginal.Strategies.PsychrometricConstant.atmosphericPressureVarInfo;} 
        }

        public static VarInfo albedoVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylorOriginal.Strategies.NetRadiationEquilibrium.albedoVarInfo;} 
        }

        public static VarInfo latentHeatVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylorOriginal.Strategies.NetRadiationEquilibrium.latentHeatVarInfo;} 
        }

        public static VarInfo transmissionCoefficientVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylorOriginal.Strategies.NetRadiationEquilibrium.transmissionCoefficientVarInfo;} 
        }

        public static VarInfo netLongwaveConstantVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylorOriginal.Strategies.NetRadiationEquilibrium.netLongwaveConstantVarInfo;} 
        }

        public static VarInfo alphaPTVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylorOriginal.Strategies.PriestleyTaylorPotentialET.alphaPTVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s1,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRate r,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary a,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.netRadiationEquivalentEvaporation.CurrentValue=a.netRadiationEquivalentEvaporation;
                SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r9 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.psychrometricConstant);
                if(r9.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r9);}
                RangeBasedCondition r10 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.slopeVapourPressure);
                if(r10.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r10);}
                RangeBasedCondition r11 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
                if(r11.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.netRadiationEquivalentEvaporation.ValueType)){prc.AddCondition(r11);}
                RangeBasedCondition r12 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.equilibriumEvaporation);
                if(r12.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r12);}
                RangeBasedCondition r13 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRateVarInfo.potentialEvapotranspiration);
                if(r13.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r13);}

                string ret = "";
                ret += _PsychrometricConstant.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _SlopeSaturationVapourPressure.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _NetRadiationEquilibrium.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _EquilibriumEvaporation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _PriestleyTaylorPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPriestleyTaylorOriginal, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s1,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRate r,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary a,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.globalRadiation.CurrentValue=ex.globalRadiation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.globalRadiation);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenousVarInfo.globalRadiation.ValueType)){prc.AddCondition(r2);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("atmosphericPressure")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("albedo")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("transmissionCoefficient")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("netLongwaveConstant")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("alphaPT")));
                string ret = "";
                ret += _PsychrometricConstant.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _SlopeSaturationVapourPressure.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _NetRadiationEquilibrium.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _EquilibriumEvaporation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                ret += _PriestleyTaylorPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorOriginal.Strategies.SticsPriestleyTaylorOriginal");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPriestleyTaylorOriginal, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s1,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRate r,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary a,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPriestleyTaylorOriginal, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s1,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRate r,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary a,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
        NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
        EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
        PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

        private void EstimateOfAssociatedClasses(SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalState s1,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalRate r,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalAuxiliary a,SiriusQualitySticsPriestleyTaylorOriginal.DomainClass.SticsPriestleyTaylorOriginalExogenous ex)
        {
            _PsychrometricConstant.Estimate(s,s1, r, a, ex);
            _SlopeSaturationVapourPressure.Estimate(s,s1, r, a, ex);
            _NetRadiationEquilibrium.Estimate(s,s1, r, a, ex);
            _EquilibriumEvaporation.Estimate(s,s1, r, a, ex);
            _PriestleyTaylorPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPriestleyTaylorOriginalComponent(SticsPriestleyTaylorOriginalComponent toCopy): this() // copy constructor 
        {
                atmosphericPressure = toCopy.atmosphericPressure;
                albedo = toCopy.albedo;
                latentHeat = toCopy.latentHeat;
                transmissionCoefficient = toCopy.transmissionCoefficient;
                netLongwaveConstant = toCopy.netLongwaveConstant;
                alphaPT = toCopy.alphaPT;
            }
        }
    }
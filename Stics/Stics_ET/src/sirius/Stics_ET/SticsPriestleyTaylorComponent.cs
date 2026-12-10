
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

using SiriusQualitySticsPriestleyTaylor.DomainClass;
namespace SiriusQualitySticsPriestleyTaylor.Strategies
{
    public class SticsPriestleyTaylorComponent : IStrategySiriusQualitySticsPriestleyTaylor
    {
        public SticsPriestleyTaylorComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_PsychrometricConstantFromLatentHeat, "latentHeat");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "latentHeat");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "albedo");
            _parameters0_0.Add(v3);
            VarInfo v4 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "transmissionCoefficient");
            _parameters0_0.Add(v4);
            VarInfo v5 = new CompositeStrategyVarInfo(_NetRadiationEquilibrium, "netLongwaveConstant");
            _parameters0_0.Add(v5);
            VarInfo v6 = new CompositeStrategyVarInfo(_PriestleyTaylorPotentialET, "alphaPT");
            _parameters0_0.Add(v6);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous);
            pd2.PropertyName = "globalRadiation";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.globalRadiation).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.globalRadiation);
            _inputs0_0.Add(pd2);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd3.PropertyName = "psychrometricConstant";
            pd3.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd4.PropertyName = "slopeVapourPressure";
            pd4.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure);
            _outputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd5.PropertyName = "netRadiationEquivalentEvaporation";
            pd5.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
            _outputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd6.PropertyName = "equilibriumEvaporation";
            pd6.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation);
            _outputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate);
            pd7.PropertyName = "potentialEvapotranspiration";
            pd7.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd7);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylor.Strategies.PsychrometricConstantFromLatentHeat).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylor.Strategies.SlopeSaturationVapourPressure).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylor.Strategies.NetRadiationEquilibrium).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylor.Strategies.EquilibriumEvaporation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylor.Strategies.PriestleyTaylorPotentialET).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "Potential evapotranspiration after Priestley and Taylor as implemented in STICS (station parameter P_codeetp = 4). AgMIP Wheat ET study 2 module code STPTXX. This is what the STICS book calls a reference potential evapotranspiration: a potential ET for a reference canopy, that canopy being standard well-watered grass, with the surface fixed inside the equations through a hard-coded albedo and coefficients calibrated for it. The crop is introduced afterwards by the crop-coefficient approach of Brisson (1992): ketp.f90 l. 73-78 computes eo = tetp * P_kmax, P_kmax being the maximum crop coefficient relative to that reference. It is the FAO Kc approach with Penman (1948) as the reference, not the FAO-56 Penman-Monteith grass ET0, which specifies another surface (albedo 0.23, height 0.12 m, surface resistance 70 s m-1) that this formulation does not reach, having no surface resistance. Plant height, LAI and canopy resistance are therefore not inputs, which is why the AgMIP ET2 factors PHTD and LAID cannot act on this module. Inputs: meanTemperature (degC) and globalRadiation (MJ m-2 d-1) daily; alphaPT, albedo, latentHeat (MJ kg-1), transmissionCoefficient and netLongwaveConstant (MJ m-2 d-1) as parameters. The psychrometric constant is paired with latentHeat by PsychrometricConstantFromLatentHeat, as the AgMIP ET2 protocol prescribes, so the atmospheric pressure is no longer an input: STICS derives gamma from P_patm with a coefficient that already lumps in a fixed latent heat, which is inconsistent as soon as lambda is a treatment factor. SticsPriestleyTaylorOriginal is this same chain with gamma derived from the station pressure, as a STICS run executes it. Five outputs, returned in call-chain order, with potentialEvapotranspiration (mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, netRadiationEquivalentEvaporation, equilibriumEvaporation, potentialEvapotranspiration. Call with keyword arguments, or read the order from the OutputLink elements of this composition." ;}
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
            return new List<Type>() {  typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState), typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState), typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate), typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary), typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous)};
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
                _NetRadiationEquilibrium.latentHeat = value;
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
            _PsychrometricConstantFromLatentHeat.SetParametersDefaultValue();
            _SlopeSaturationVapourPressure.SetParametersDefaultValue();
            _NetRadiationEquilibrium.SetParametersDefaultValue();
            _EquilibriumEvaporation.SetParametersDefaultValue();
            _PriestleyTaylorPotentialET.SetParametersDefaultValue();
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

            albedoVarInfo.Name = "albedo";
            albedoVarInfo.Description = "surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23";
            albedoVarInfo.MaxValue = 1;
            albedoVarInfo.MinValue = 0;
            albedoVarInfo.DefaultValue = 0.20;
            albedoVarInfo.Units = "";
            albedoVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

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

        public static VarInfo latentHeatVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylor.Strategies.PsychrometricConstantFromLatentHeat.latentHeatVarInfo;} 
        }

        public static VarInfo albedoVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylor.Strategies.NetRadiationEquilibrium.albedoVarInfo;} 
        }

        public static VarInfo transmissionCoefficientVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylor.Strategies.NetRadiationEquilibrium.transmissionCoefficientVarInfo;} 
        }

        public static VarInfo netLongwaveConstantVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylor.Strategies.NetRadiationEquilibrium.netLongwaveConstantVarInfo;} 
        }

        public static VarInfo alphaPTVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylor.Strategies.PriestleyTaylorPotentialET.alphaPTVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation.CurrentValue=a.netRadiationEquivalentEvaporation;
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r8 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant);
                if(r8.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r8);}
                RangeBasedCondition r9 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure);
                if(r9.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r9);}
                RangeBasedCondition r10 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
                if(r10.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation.ValueType)){prc.AddCondition(r10);}
                RangeBasedCondition r11 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation);
                if(r11.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r11);}
                RangeBasedCondition r12 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration);
                if(r12.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r12);}

                string ret = "";
                ret += _PsychrometricConstantFromLatentHeat.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _SlopeSaturationVapourPressure.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _NetRadiationEquilibrium.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _EquilibriumEvaporation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _PriestleyTaylorPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.globalRadiation.CurrentValue=ex.globalRadiation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.globalRadiation);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.globalRadiation.ValueType)){prc.AddCondition(r2);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("albedo")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("transmissionCoefficient")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("netLongwaveConstant")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("alphaPT")));
                string ret = "";
                ret += _PsychrometricConstantFromLatentHeat.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _SlopeSaturationVapourPressure.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _NetRadiationEquilibrium.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _EquilibriumEvaporation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                ret += _PriestleyTaylorPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylor.Strategies.SticsPriestleyTaylor");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPriestleyTaylor, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
        NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
        EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
        PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

        private void EstimateOfAssociatedClasses(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
            _PsychrometricConstantFromLatentHeat.Estimate(s,s1, r, a, ex);
            _SlopeSaturationVapourPressure.Estimate(s,s1, r, a, ex);
            _NetRadiationEquilibrium.Estimate(s,s1, r, a, ex);
            _EquilibriumEvaporation.Estimate(s,s1, r, a, ex);
            _PriestleyTaylorPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPriestleyTaylorComponent(SticsPriestleyTaylorComponent toCopy): this() // copy constructor 
        {
                latentHeat = toCopy.latentHeat;
                albedo = toCopy.albedo;
                transmissionCoefficient = toCopy.transmissionCoefficient;
                netLongwaveConstant = toCopy.netLongwaveConstant;
                alphaPT = toCopy.alphaPT;
            }
        }
    }
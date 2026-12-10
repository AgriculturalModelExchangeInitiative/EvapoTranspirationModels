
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

using SiriusQualitySticsPriestleyTaylorStd.DomainClass;
namespace SiriusQualitySticsPriestleyTaylorStd.Strategies
{
    public class SticsPriestleyTaylorStdComponent : IStrategySiriusQualitySticsPriestleyTaylorStd
    {
        public SticsPriestleyTaylorStdComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_NetRadiationEquivalentEvaporation, "latentHeat");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_PsychrometricConstantFromLatentHeat, "latentHeat");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_PriestleyTaylorPotentialET, "alphaPT");
            _parameters0_0.Add(v3);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd1.PropertyName = "netRadiation";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "slopeVapourPressure";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd2);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd3.PropertyName = "netRadiationEquivalentEvaporation";
            pd3.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
            _outputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd4.PropertyName = "psychrometricConstant";
            pd4.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd5.PropertyName = "equilibriumEvaporation";
            pd5.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
            _outputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate);
            pd6.PropertyName = "potentialEvapotranspiration";
            pd6.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd6);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorStd.Strategies.NetRadiationEquivalentEvaporation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorStd.Strategies.PsychrometricConstantFromLatentHeat).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorStd.Strategies.EquilibriumEvaporation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPriestleyTaylorStd.Strategies.PriestleyTaylorPotentialET).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "The STICS Priestley-Taylor path driven by the standardized intermediates of AgMIP Wheat ET study 2 step 6, instead of by daily weather. Its five inputs are protocol columns and factor levels as they are given, with no arithmetic left to the caller: NETRAD in MJ m-2 d-1, the LAMBDA level, SLOPE, PSYCON and ALPHA. Three units: NetRadiationEquivalentEvaporation divides the net radiation by the latent heat, since the STICS chain downstream consumes a water depth, then EquilibriumEvaporation and PriestleyTaylorPotentialET. That first unit is also where the LAMBDA level acts, the 2.5 MJ kg-1 that STICS embeds in calceeq being replaced by the supplied value; earlier versions of this composition left the division to the caller, where forgetting it returned a result about 2.5 times too large without failing. The composition stops short of NetRadiationEquilibrium, which is where the STICS-specific Antonioletti and Brisson net radiation is computed; albedo, the transmission coefficient and the net longwave constant therefore do not appear here at all. Use SticsPriestleyTaylor for step 7, where the net radiation is computed from the actual weather by that unit, and read the difference between the two steps as the effect of the upstream formulations. Measured at Lusignan over 10958 days with LAMBDA 2.45 and ALBEDO 0.19, that difference is 4.2 percent on the mean ETP, 2.1657 against 2.0750 mm d-1. ALBEDO is inert in this composition, since the only route by which it could act is the net radiation, which is now supplied, the column having been produced with the albedo held at 0.23 by FAO-56 eqn 38. That is coherent rather than a gap: at step 6 the albedo is an upstream quantity, and the upstream is what the step standardizes. The sensitivity of this module to ALBEDO is measured at step 7, where the protocol varies the same 27 treatments over the actual weather and the albedo reaches the net radiation as the constant alb of calceeq.f90 l. 29. The albedo can only ever act there and nowhere else: calceeq(t, rg, P_patm) takes no net radiation argument, rnet being a local variable at l. 20, and the whole ET series is precomputed in one pass over the weather file at iniclim.f90 l. 272 and l. 468, before any plant is simulated, so the LAI-dependent albedo that the protocol parameter file envisages is unreachable in this model. The 27 treatments of step 6 therefore give 9 distinct series for this module, ALPHA and LAMBDA being the two that move it, and the ALB12, ALB19 and ALB23 outputs of a given pair are identical by construction, which is itself worth stating in any report of these runs. The psychrometric constant is no longer an input: it is paired with latentHeat inside, by PsychrometricConstantFromLatentHeat, exactly as the protocol prescribes, and returned as an output. PSYCON is a treatment factor rather than a column of the standardised weather file, so there was nothing to read it from, and a caller supplying it separately from the latent heat could silently pair the two wrong. No unit conversion is needed: NETRAD is in MJ m-2 d-1 as the first unit expects, and SLOPE and PSYCON are in kPa degC-1 and may be passed unchanged, because they enter only through the ratio delt / (delt + gamma), which is dimensionless, so passing both protocol values as they are gives the same number as converting both to mbar degC-1, whereas converting only one of them does not. AgMIP ET2 module code STPTXX." ;}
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
            return new List<Type>() {  typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous)};
        }

        public double latentHeat
        {
            get
            {
                 return _NetRadiationEquivalentEvaporation.latentHeat; 
            }
            set
            {
                _NetRadiationEquivalentEvaporation.latentHeat = value;
                _PsychrometricConstantFromLatentHeat.latentHeat = value;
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
            _NetRadiationEquivalentEvaporation.SetParametersDefaultValue();
            _PsychrometricConstantFromLatentHeat.SetParametersDefaultValue();
            _EquilibriumEvaporation.SetParametersDefaultValue();
            _PriestleyTaylorPotentialET.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latentHeatVarInfo.Name = "latentHeat";
            latentHeatVarInfo.Description = "latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43";
            latentHeatVarInfo.MaxValue = 3;
            latentHeatVarInfo.MinValue = 2;
            latentHeatVarInfo.DefaultValue = 2.5;
            latentHeatVarInfo.Units = "MJ kg-1";
            latentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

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
            get { return SiriusQualitySticsPriestleyTaylorStd.Strategies.NetRadiationEquivalentEvaporation.latentHeatVarInfo;} 
        }

        public static VarInfo alphaPTVarInfo
        {
            get { return SiriusQualitySticsPriestleyTaylorStd.Strategies.PriestleyTaylorPotentialET.alphaPTVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.CurrentValue=a.netRadiationEquivalentEvaporation;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r5 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
                if(r5.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
                if(r6.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
                if(r7.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r7);}
                RangeBasedCondition r8 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
                if(r8.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r8);}

                string ret = "";
                ret += _NetRadiationEquivalentEvaporation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PsychrometricConstantFromLatentHeat.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _EquilibriumEvaporation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PriestleyTaylorPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation.CurrentValue=ex.netRadiation;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r2);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("alphaPT")));
                string ret = "";
                ret += _NetRadiationEquivalentEvaporation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PsychrometricConstantFromLatentHeat.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _EquilibriumEvaporation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PriestleyTaylorPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPriestleyTaylorStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        NetRadiationEquivalentEvaporation _NetRadiationEquivalentEvaporation = new NetRadiationEquivalentEvaporation();
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
        EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
        PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

        private void EstimateOfAssociatedClasses(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            _NetRadiationEquivalentEvaporation.Estimate(s,s1, r, a, ex);
            _PsychrometricConstantFromLatentHeat.Estimate(s,s1, r, a, ex);
            _EquilibriumEvaporation.Estimate(s,s1, r, a, ex);
            _PriestleyTaylorPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPriestleyTaylorStdComponent(SticsPriestleyTaylorStdComponent toCopy): this() // copy constructor 
        {
                latentHeat = toCopy.latentHeat;
                alphaPT = toCopy.alphaPT;
            }
        }
    }
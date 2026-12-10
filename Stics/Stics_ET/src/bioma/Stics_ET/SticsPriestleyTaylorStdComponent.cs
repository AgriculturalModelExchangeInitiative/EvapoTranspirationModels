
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

using SticsPriestleyTaylorStd.DomainClass;
namespace SticsPriestleyTaylorStd.Strategies
{
    public class SticsPriestleyTaylorStdComponent : IStrategySticsPriestleyTaylorStd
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
            pd1.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd1.PropertyName = "netRadiation";
            pd1.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "slopeVapourPressure";
            pd2.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd2);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd3.PropertyName = "netRadiationEquivalentEvaporation";
            pd3.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
            _outputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd4.PropertyName = "psychrometricConstant";
            pd4.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd5.PropertyName = "equilibriumEvaporation";
            pd5.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
            _outputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate);
            pd6.PropertyName = "potentialEvapotranspiration";
            pd6.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd6);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SticsPriestleyTaylorStd.Strategies.NetRadiationEquivalentEvaporation).FullName);
            lAssStrat0_0.Add(typeof(SticsPriestleyTaylorStd.Strategies.PsychrometricConstantFromLatentHeat).FullName);
            lAssStrat0_0.Add(typeof(SticsPriestleyTaylorStd.Strategies.EquilibriumEvaporation).FullName);
            lAssStrat0_0.Add(typeof(SticsPriestleyTaylorStd.Strategies.PriestleyTaylorPotentialET).FullName);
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
            return new List<Type>() {  typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous)};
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
            get { return SticsPriestleyTaylorStd.Strategies.NetRadiationEquivalentEvaporation.latentHeatVarInfo;} 
        }

        public static VarInfo alphaPTVarInfo
        {
            get { return SticsPriestleyTaylorStd.Strategies.PriestleyTaylorPotentialET.alphaPTVarInfo;} 
        }

        public string TestPostConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.CurrentValue=a.netRadiationEquivalentEvaporation;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r5 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
                if(r5.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
                if(r6.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
                if(r7.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r7);}
                RangeBasedCondition r8 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
                if(r8.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r8);}

                string ret = "";
                ret += _NetRadiationEquivalentEvaporation.TestPostConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PsychrometricConstantFromLatentHeat.TestPostConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _EquilibriumEvaporation.TestPostConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PriestleyTaylorPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component .SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation.CurrentValue=ex.netRadiation;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r2);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("alphaPT")));
                string ret = "";
                ret += _NetRadiationEquivalentEvaporation.TestPreConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PsychrometricConstantFromLatentHeat.TestPreConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _EquilibriumEvaporation.TestPreConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                ret += _PriestleyTaylorPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SticsPriestleyTaylorStd.Strategies.SticsPriestleyTaylorStd");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component .SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPriestleyTaylorStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        NetRadiationEquivalentEvaporation _NetRadiationEquivalentEvaporation = new NetRadiationEquivalentEvaporation();
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
        EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
        PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

        private void EstimateOfAssociatedClasses(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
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
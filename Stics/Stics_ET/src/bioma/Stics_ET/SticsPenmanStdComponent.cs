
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

using SticsPenmanStd.DomainClass;
namespace SticsPenmanStd.Strategies
{
    public class SticsPenmanStdComponent : IStrategySticsPenmanStd
    {
        public SticsPenmanStdComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_PsychrometricConstantFromLatentHeat, "latentHeat");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_PenmanPotentialET, "latentHeat");
            _parameters0_0.Add(v2);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd1.PropertyName = "netRadiation";
            pd1.PropertyType = (SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd2.PropertyName = "slopeVapourPressure";
            pd2.PropertyType = (SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd3.PropertyName = "saturationDeficit";
            pd3.PropertyType = (SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SticsPenmanStd.DomainClass.SticsPenmanStdExogenous);
            pd4.PropertyName = "windSpeed";
            pd4.PropertyType = (SticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed);
            _inputs0_0.Add(pd4);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd5.PropertyName = "psychrometricConstant";
            pd5.PropertyType = (SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SticsPenmanStd.DomainClass.SticsPenmanStdRate);
            pd6.PropertyName = "potentialEvapotranspiration";
            pd6.PropertyType = (SticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd6);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SticsPenmanStd.Strategies.PsychrometricConstantFromLatentHeat).FullName);
            lAssStrat0_0.Add(typeof(SticsPenmanStd.Strategies.PenmanPotentialET).FullName);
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
            return new List<Type>() {  typeof(SticsPenmanStd.DomainClass.SticsPenmanStdState), typeof(SticsPenmanStd.DomainClass.SticsPenmanStdState), typeof(SticsPenmanStd.DomainClass.SticsPenmanStdRate), typeof(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary), typeof(SticsPenmanStd.DomainClass.SticsPenmanStdExogenous)};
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

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
            _PsychrometricConstantFromLatentHeat.SetParametersDefaultValue();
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
        }

        public static VarInfo latentHeatVarInfo
        {
            get { return SticsPenmanStd.Strategies.PsychrometricConstantFromLatentHeat.latentHeatVarInfo;} 
        }

        public string TestPostConditions(SticsPenmanStd.DomainClass.SticsPenmanStdState s,SticsPenmanStd.DomainClass.SticsPenmanStdState s1,SticsPenmanStd.DomainClass.SticsPenmanStdRate r,SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r6 = new RangeBasedCondition(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant);
                if(r6.ApplicableVarInfoValueTypes.Contains( SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration);
                if(r7.ApplicableVarInfoValueTypes.Contains( SticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r7);}

                string ret = "";
                ret += _PsychrometricConstantFromLatentHeat.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanStd.Strategies.SticsPenmanStd");
                ret += _PenmanPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SticsPenmanStd.Strategies.SticsPenmanStd");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component .SticsPenmanStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPenmanStd.DomainClass.SticsPenmanStdState s,SticsPenmanStd.DomainClass.SticsPenmanStdState s1,SticsPenmanStd.DomainClass.SticsPenmanStdRate r,SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed.CurrentValue=ex.windSpeed;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit);
                if(r3.ApplicableVarInfoValueTypes.Contains( SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed);
                if(r4.ApplicableVarInfoValueTypes.Contains( SticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed.ValueType)){prc.AddCondition(r4);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                string ret = "";
                ret += _PsychrometricConstantFromLatentHeat.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanStd.Strategies.SticsPenmanStd");
                ret += _PenmanPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SticsPenmanStd.Strategies.SticsPenmanStd");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component .SticsPenmanStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPenmanStd.DomainClass.SticsPenmanStdState s,SticsPenmanStd.DomainClass.SticsPenmanStdState s1,SticsPenmanStd.DomainClass.SticsPenmanStdRate r,SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPenmanStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPenmanStd.DomainClass.SticsPenmanStdState s,SticsPenmanStd.DomainClass.SticsPenmanStdState s1,SticsPenmanStd.DomainClass.SticsPenmanStdRate r,SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
        PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

        private void EstimateOfAssociatedClasses(SticsPenmanStd.DomainClass.SticsPenmanStdState s,SticsPenmanStd.DomainClass.SticsPenmanStdState s1,SticsPenmanStd.DomainClass.SticsPenmanStdRate r,SticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex)
        {
            _PsychrometricConstantFromLatentHeat.Estimate(s,s1, r, a, ex);
            _PenmanPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPenmanStdComponent(SticsPenmanStdComponent toCopy): this() // copy constructor 
        {
                latentHeat = toCopy.latentHeat;
            }
        }
    }

using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorOriginal.DomainClass
                        {
                            public class SticsPriestleyTaylorOriginalExogenous : ICloneable, IDomainClass
                            {
                                private double _meanTemperature;
                                private double _globalRadiation;
                                private ParametersIO _parametersIO;

                                public SticsPriestleyTaylorOriginalExogenous()
                                {
                                    _parametersIO = new ParametersIO(this);
                                }

                                public SticsPriestleyTaylorOriginalExogenous(SticsPriestleyTaylorOriginalExogenous toCopy, bool copyAll) // copy constructor 
                                {
                                    if (copyAll)
                                    {
                                                meanTemperature = toCopy.meanTemperature;
                                                globalRadiation = toCopy.globalRadiation;
                                            }
                                        }

                                        public double meanTemperature
    {
        get { return this._meanTemperature; }
        set { this._meanTemperature= value; } 
    }
                                        public double globalRadiation
    {
        get { return this._globalRadiation; }
        set { this._globalRadiation= value; } 
    }

                                        public string Description
                                        {
                                            get { return "SticsPriestleyTaylorOriginalExogenous of the component";}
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
                                             _meanTemperature = default(double);
                                             _globalRadiation = default(double);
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
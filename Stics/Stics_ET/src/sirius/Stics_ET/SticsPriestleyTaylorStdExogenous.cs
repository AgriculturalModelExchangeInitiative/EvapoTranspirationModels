
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorStd.DomainClass
                        {
                            public class SticsPriestleyTaylorStdExogenous : ICloneable, IDomainClass
                            {
                                private double _netRadiation;
                                private ParametersIO _parametersIO;

                                public SticsPriestleyTaylorStdExogenous()
                                {
                                    _parametersIO = new ParametersIO(this);
                                }

                                public SticsPriestleyTaylorStdExogenous(SticsPriestleyTaylorStdExogenous toCopy, bool copyAll) // copy constructor 
                                {
                                    if (copyAll)
                                    {
                                                netRadiation = toCopy.netRadiation;
                                            }
                                        }

                                        public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
    }

                                        public string Description
                                        {
                                            get { return "SticsPriestleyTaylorStdExogenous of the component";}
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
                                             _netRadiation = default(double);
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
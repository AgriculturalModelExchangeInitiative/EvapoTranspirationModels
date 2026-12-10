
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorStd.DomainClass
                                {
                                    public class SticsPriestleyTaylorStdExogenousVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _netRadiation = new VarInfo();

                                        static SticsPriestleyTaylorStdExogenousVarInfo()
                                        {
                                            SticsPriestleyTaylorStdExogenousVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorStdExogenous Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorStdExogenous";}
                                        }

                                        public static  VarInfo netRadiation
                                        {
                                            get { return _netRadiation;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _netRadiation.Name = "netRadiation";
                                            _netRadiation.Description = "net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux";
                                            _netRadiation.MaxValue = 40;
                                            _netRadiation.MinValue = -20;
                                            _netRadiation.DefaultValue = 4.8096;
                                            _netRadiation.Units = "MJ m-2 d-1";
                                            _netRadiation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }
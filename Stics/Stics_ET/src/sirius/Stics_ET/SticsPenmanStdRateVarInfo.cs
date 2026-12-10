
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanStd.DomainClass
                                {
                                    public class SticsPenmanStdRateVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _potentialEvapotranspiration = new VarInfo();

                                        static SticsPenmanStdRateVarInfo()
                                        {
                                            SticsPenmanStdRateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanStdRate Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanStdRate";}
                                        }

                                        public static  VarInfo potentialEvapotranspiration
                                        {
                                            get { return _potentialEvapotranspiration;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _potentialEvapotranspiration.Name = "potentialEvapotranspiration";
                                            _potentialEvapotranspiration.Description = "Penman potential evapotranspiration; STICS etpp";
                                            _potentialEvapotranspiration.MaxValue = 30;
                                            _potentialEvapotranspiration.MinValue = 0;
                                            _potentialEvapotranspiration.DefaultValue = -1D;
                                            _potentialEvapotranspiration.Units = "mm d-1";
                                            _potentialEvapotranspiration.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }
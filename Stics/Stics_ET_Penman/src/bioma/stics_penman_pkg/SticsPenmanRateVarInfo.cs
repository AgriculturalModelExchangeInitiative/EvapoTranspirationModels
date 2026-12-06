
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SticsPenman.DomainClass
                                {
                                    public class SticsPenmanRateVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _referenceEvapotranspiration = new VarInfo();

                                        static SticsPenmanRateVarInfo()
                                        {
                                            SticsPenmanRateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanRate Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanRate";}
                                        }

                                        public static  VarInfo referenceEvapotranspiration
                                        {
                                            get { return _referenceEvapotranspiration;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _referenceEvapotranspiration.Name = "referenceEvapotranspiration";
                                            _referenceEvapotranspiration.Description = "Penman reference evapotranspiration; STICS etpp";
                                            _referenceEvapotranspiration.MaxValue = 30;
                                            _referenceEvapotranspiration.MinValue = 0;
                                            _referenceEvapotranspiration.DefaultValue = -1D;
                                            _referenceEvapotranspiration.Units = "mm d-1";
                                            _referenceEvapotranspiration.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }
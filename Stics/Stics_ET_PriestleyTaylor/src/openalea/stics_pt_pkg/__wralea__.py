
# -*- coding: latin-1 -*-
# This file has been generated at Sun Dec  6 03:33:51 2026

from openalea.core import *


__name__ = 'amei.stics.et.priestleytaylor'

__editable__ = True
__version__ = '0.0.1'
__license__ = 'CECILL-C'
__authors__ = 'AMEI Consortium'
__institutes__ = ''
__description__ = 'CropML Model library.'
__url__ = 'http://crop2ml.org'
__icon__ = ''
__alias__ = ['SticsPriestleyTaylor']


__all__ = ['psychrometricconstant_model_psychrometricconstant', 'slopesaturationvapourpressure_model_slopesaturationvapourpressure', 'netradiationequilibrium_model_netradiationequilibrium', 'equilibriumevaporation_model_equilibriumevaporation', 'priestleytaylorreferenceet_model_priestleytaylorreferenceet', 'SticsPriestleyTaylor']



psychrometricconstant_model_psychrometricconstant = Factory(name='PsychrometricConstant',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='psychrometricconstant',
                nodeclass='model_psychrometricconstant',
                inputs=[{'name': 'atmosphericPressure', 'interface': IFloat(min=500, max=1100, step=1.000000), 'value': 1000.0}],
                outputs=[{'name': 'psychrometricConstant', 'interface': IFloat(min=0, max=1, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




slopesaturationvapourpressure_model_slopesaturationvapourpressure = Factory(name='SlopeSaturationVapourPressure',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='slopesaturationvapourpressure',
                nodeclass='model_slopesaturationvapourpressure',
                inputs=[{'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}],
                outputs=[{'name': 'slopeVapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




netradiationequilibrium_model_netradiationequilibrium = Factory(name='NetRadiationEquilibrium',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='netradiationequilibrium',
                nodeclass='model_netradiationequilibrium',
                inputs=[{'name': 'globalRadiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 10.0}, {'name': 'albedo', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.2}, {'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.5}, {'name': 'transmissionCoefficient', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.72}, {'name': 'netLongwaveConstant', 'interface': IFloat(min=0, max=10, step=1.000000), 'value': 0.9504}],
                outputs=[{'name': 'netRadiationEquivalentEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




equilibriumevaporation_model_equilibriumevaporation = Factory(name='EquilibriumEvaporation',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='equilibriumevaporation',
                nodeclass='model_equilibriumevaporation',
                inputs=[{'name': 'slopeVapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 1.0975}, {'name': 'psychrometricConstant', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.65}, {'name': 'netRadiationEquivalentEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000), 'value': 1.9238}],
                outputs=[{'name': 'equilibriumEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




priestleytaylorreferenceet_model_priestleytaylorreferenceet = Factory(name='PriestleyTaylorReferenceET',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='priestleytaylorreferenceet',
                nodeclass='model_priestleytaylorreferenceet',
                inputs=[{'name': 'equilibriumEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000), 'value': 1.2082}, {'name': 'alphaPT', 'interface': IFloat(min=0, max=3, step=1.000000), 'value': 1.26}],
                outputs=[{'name': 'referenceEvapotranspiration', 'interface': IFloat(min=0, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




SticsPriestleyTaylor = CompositeNodeFactory(name='SticsPriestleyTaylor',
                             description=('\n'
 '\n'
 '    STICS Priestley-Taylor potential evapotranspiration\n'
 '    -Version: 1.0  -Time step: 1\n'
 '    Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)\n'
 '    Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, '
 '81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths '
 'relative to stics/src/: utilities/climate/calceeq.f90 l. 11-41 (the whole '
 'function) and initializations/iniclim.f90 l. 468-483 (call site, alpha and '
 'clamp)\n'
 '    Institution: INRAE\n'
 '    ExtendedDescription: Potential evapotranspiration after Priestley and '
 'Taylor as implemented in STICS (station parameter P_codeetp = 4). AgMIP '
 'Wheat ET study 2 module code STPTXX. This is a potential ET, not a '
 'reference-crop ET0: no plant height, LAI or canopy resistance enters it. '
 'Inputs: meanTemperature (degC) and globalRadiation (MJ m-2 d-1) daily; '
 'atmosphericPressure (mbar), alphaPT, albedo, latentHeat (MJ kg-1), '
 'transmissionCoefficient and netLongwaveConstant (MJ m-2 d-1) as parameters. '
 'Five outputs, returned in call-chain order, with referenceEvapotranspiration '
 '(mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, '
 'netRadiationEquivalentEvaporation, equilibriumEvaporation, '
 'referenceEvapotranspiration. Call with keyword arguments, or read the order '
 'from the OutputLink elements of this composition.\n'
 '    ShortDescription: Computes the STICS Priestley-Taylor potential '
 'evapotranspiration from daily weather, for the AgMIP Wheat ET2 exercise.\n'),
                             category='',
                             doc='',
                             inputs=[  {  'interface': IFloat(min=500, max=1100, step=1.000000),
      'name': 'atmosphericPressure',
      'value': 1000.0},
   {  'interface': IFloat(min=-50, max=60, step=1.000000),
      'name': 'meanTemperature',
      'value': 15.0},
   {  'interface': IFloat(min=0, max=50, step=1.000000),
      'name': 'globalRadiation',
      'value': 10.0},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'albedo',
      'value': 0.2},
   {  'interface': IFloat(min=2, max=3, step=1.000000),
      'name': 'latentHeat',
      'value': 2.5},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'transmissionCoefficient',
      'value': 0.72},
   {  'interface': IFloat(min=0, max=10, step=1.000000),
      'name': 'netLongwaveConstant',
      'value': 0.9504},
   {  'interface': IFloat(min=0, max=3, step=1.000000),
      'name': 'alphaPT',
      'value': 1.26}],
                             outputs=[  {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'psychrometricConstant'},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'slopeVapourPressure'},
   {  'interface': IFloat(min=-10, max=30, step=1.000000),
      'name': 'netRadiationEquivalentEvaporation'},
   {  'interface': IFloat(min=-10, max=30, step=1.000000),
      'name': 'equilibriumEvaporation'},
   {  'interface': IFloat(min=0, max=30, step=1.000000),
      'name': 'referenceEvapotranspiration'}],
                             elt_factory={  2: ('amei.stics.et.priestleytaylor', 'PsychrometricConstant'),
   3: ('amei.stics.et.priestleytaylor', 'SlopeSaturationVapourPressure'),
   4: ('amei.stics.et.priestleytaylor', 'NetRadiationEquilibrium'),
   5: ('amei.stics.et.priestleytaylor', 'EquilibriumEvaporation'),
   6: ('amei.stics.et.priestleytaylor', 'PriestleyTaylorReferenceET')},
                             elt_connections={  102369033934056: (2, 0, '__out__', 0),
   102369033934088: (3, 0, '__out__', 1),
   102369033934120: (4, 0, '__out__', 2),
   102369033934152: (5, 0, '__out__', 3),
   102369033934184: (6, 0, '__out__', 4),
   102369033934216: ('__in__', 0, 2, 0),
   102369033934248: ('__in__', 1, 3, 0),
   102369033934280: ('__in__', 2, 4, 0),
   102369033934312: ('__in__', 3, 4, 1),
   102369033934344: ('__in__', 4, 4, 2),
   102369033934376: ('__in__', 5, 4, 3),
   102369033934408: ('__in__', 6, 4, 4),
   102369033934440: ('__in__', 7, 6, 1),
   102369033934472: (2, 0, 5, 1),
   102369033934504: (3, 0, 5, 0),
   102369033934536: (4, 0, 5, 2),
   102369033934568: (5, 0, 6, 0)},
                             elt_data={  2: {  'block': False,
         'caption': 'PsychrometricConstant',
         'delay': 0,
         'hide': True,
         'id': 2,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -83,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   3: {  'block': False,
         'caption': 'SlopeSaturationVapourPressure',
         'delay': 0,
         'hide': True,
         'id': 3,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -27.444444444444443,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   4: {  'block': False,
         'caption': 'NetRadiationEquilibrium',
         'delay': 0,
         'hide': True,
         'id': 4,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 28.111111111111114,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   5: {  'block': False,
         'caption': 'EquilibriumEvaporation',
         'delay': 0,
         'hide': True,
         'id': 5,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 1.1111111111111143,
         'posy': 250.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   6: {  'block': False,
         'caption': 'PriestleyTaylorReferenceET',
         'delay': 0,
         'hide': True,
         'id': 6,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 83.66666666666667,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   '__in__': {  'block': False,
                'caption': 'In',
                'delay': 0,
                'hide': True,
                'id': 0,
                'lazy': True,
                'port_hide_changed': set(),
                'posx': 250.0,
                'posy': 0,
                'priority': 0,
                'use_user_color': True,
                'user_application': None,
                'user_color': None},
   '__out__': {  'block': False,
                 'caption': 'Out',
                 'delay': 0,
                 'hide': True,
                 'id': 1,
                 'lazy': True,
                 'port_hide_changed': set(),
                 'posx': 250.0,
                 'posy': 500,
                 'priority': 0,
                 'use_user_color': True,
                 'user_application': None,
                 'user_color': None}},
                             elt_value={2: [], 3: [], 4: [], 5: [], 6: [], '__in__': [], '__out__': []},
                             elt_ad_hoc={  2: {'position': [-83, 125.0], 'userColor': None, 'useUserColor': True},
   3: {'position': [-27.444444444444443, 125.0], 'userColor': None, 'useUserColor': True},
   4: {'position': [28.111111111111114, 125.0], 'userColor': None, 'useUserColor': True},
   5: {'position': [1.1111111111111143, 250.0], 'userColor': None, 'useUserColor': True},
   6: {'position': [83.66666666666667, 125.0], 'userColor': None, 'useUserColor': True},
   '__in__': {'position': [250.0, 0], 'userColor': None, 'useUserColor': True},
   '__out__': {'position': [250.0, 500], 'userColor': None, 'useUserColor': True}},
                             lazy=True,
                             eval_algo=None,
                             )





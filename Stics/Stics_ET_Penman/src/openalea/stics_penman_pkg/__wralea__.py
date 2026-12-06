
# -*- coding: latin-1 -*-
# This file has been generated at Sun Dec  6 03:35:37 2026

from openalea.core import *


__name__ = 'amei.stics.et.penman'

__editable__ = True
__version__ = '0.0.1'
__license__ = 'CECILL-C'
__authors__ = 'AMEI Consortium'
__institutes__ = ''
__description__ = 'CropML Model library.'
__url__ = 'http://crop2ml.org'
__icon__ = ''
__alias__ = ['SticsPenman']


__all__ = ['psychrometricconstant_model_psychrometricconstant', 'slopesaturationvapourpressure_model_slopesaturationvapourpressure', 'saturationvapourpressuredeficit_model_saturationvapourpressuredeficit', 'latentheatofvaporization_model_latentheatofvaporization', 'extraterrestrialradiation_model_extraterrestrialradiation', 'insolationfraction_model_insolationfraction', 'netradiation_model_netradiation', 'penmanreferenceet_model_penmanreferenceet', 'SticsPenman']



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




saturationvapourpressuredeficit_model_saturationvapourpressuredeficit = Factory(name='SaturationVapourPressureDeficit',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='saturationvapourpressuredeficit',
                nodeclass='model_saturationvapourpressuredeficit',
                inputs=[{'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}, {'name': 'vapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 10.0}],
                outputs=[{'name': 'saturationDeficit', 'interface': IFloat(min=0, max=100, step=1.000000)}, {'name': 'saturationVapourPressure', 'interface': IFloat(min=0, max=200, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




latentheatofvaporization_model_latentheatofvaporization = Factory(name='LatentHeatOfVaporization',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='latentheatofvaporization',
                nodeclass='model_latentheatofvaporization',
                inputs=[{'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}, {'name': 'prescribeLatentHeat', 'interface': IBool, 'value': 'False'}, {'name': 'latentHeatPrescribed', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.45}],
                outputs=[{'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




extraterrestrialradiation_model_extraterrestrialradiation = Factory(name='ExtraterrestrialRadiation',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='extraterrestrialradiation',
                nodeclass='model_extraterrestrialradiation',
                inputs=[{'name': 'latitude', 'interface': IFloat(min=-90, max=90, step=1.000000), 'value': 29.652}, {'name': 'dayOfYear', 'interface': IInt(min=1, max=366, step=1), 'value': 1}],
                outputs=[{'name': 'extraterrestrialRadiation', 'interface': IFloat(min=0, max=60, step=1.000000)}, {'name': 'solarDeclination', 'interface': IFloat(min=0, max=0, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




insolationfraction_model_insolationfraction = Factory(name='InsolationFraction',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='insolationfraction',
                nodeclass='model_insolationfraction',
                inputs=[{'name': 'globalRadiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 10.0}, {'name': 'extraterrestrialRadiation', 'interface': IFloat(min=0, max=60, step=1.000000), 'value': 20.199}, {'name': 'angstromA', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.18}, {'name': 'angstromB', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.62}],
                outputs=[{'name': 'insolationFraction', 'interface': IFloat(min=0, max=1, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




netradiation_model_netradiation = Factory(name='NetRadiation',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='netradiation',
                nodeclass='model_netradiation',
                inputs=[{'name': 'globalRadiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 10.0}, {'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}, {'name': 'vapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 10.0}, {'name': 'insolationFraction', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.5082}, {'name': 'albedo', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.2}],
                outputs=[{'name': 'netLongwaveRadiation', 'interface': IFloat(min=0, max=30, step=1.000000)}, {'name': 'netRadiation', 'interface': IFloat(min=-20, max=40, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




penmanreferenceet_model_penmanreferenceet = Factory(name='PenmanReferenceET',
                authors='AMEI Consortium (wralea authors)',
                description=None,
                category='Unclassified',
                nodemodule='penmanreferenceet',
                nodeclass='model_penmanreferenceet',
                inputs=[{'name': 'netRadiation', 'interface': IFloat(min=-20, max=40, step=1.000000), 'value': 2.2186}, {'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.4655}, {'name': 'slopeVapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 1.0975}, {'name': 'psychrometricConstant', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.65}, {'name': 'saturationDeficit', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 7.0375}, {'name': 'windSpeed', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 2.0}],
                outputs=[{'name': 'referenceEvapotranspiration', 'interface': IFloat(min=0, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




SticsPenman = CompositeNodeFactory(name='SticsPenman',
                             description=('\n'
 '\n'
 '    STICS Penman potential evapotranspiration\n'
 '    -Version: 1.0  -Time step: 1\n'
 '    Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)\n'
 '    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS '
 'source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to '
 'stics/src/: utilities/climate/calpenman.f90 l. 16-77 (the whole subroutine); '
 'call site initializations/iniclim.f90 l. 521, with tvent2m set at l. 324\n'
 '    Institution: INRAE\n'
 '    ExtendedDescription: Potential evapotranspiration after Penman (1948) as '
 'implemented in STICS (station parameter P_codeetp = 2), with Brunt-type net '
 'longwave radiation. AgMIP Wheat ET study 2 module code STPXXX. This is a '
 'potential ET, not a reference-crop ET0: no plant height, LAI or canopy '
 'resistance enters it. Twelve inputs: dayOfYear, meanTemperature (degC), '
 'vapourPressure (mbar), globalRadiation (MJ m-2 d-1) and windSpeed (m s-1) '
 'daily; latitude (degree), atmosphericPressure (mbar), albedo, angstromA, '
 'angstromB, prescribeLatentHeat and latentHeatPrescribed (MJ kg-1) as '
 'parameters. The wind speed is used as given, at whatever height it was '
 'measured; STICS applies no height correction in this path. Eleven outputs, '
 'returned in call-chain order, with referenceEvapotranspiration (mm d-1) '
 'LAST, not first: psychrometricConstant, slopeVapourPressure, '
 'saturationDeficit, saturationVapourPressure, latentHeat, '
 'extraterrestrialRadiation, solarDeclination, insolationFraction, '
 'netLongwaveRadiation, netRadiation, referenceEvapotranspiration. Call with '
 'keyword arguments, or read the order from the OutputLink elements of this '
 'composition.\n'
 '    ShortDescription: Computes the STICS Penman potential evapotranspiration '
 'from daily weather, for the AgMIP Wheat ET2 exercise.\n'),
                             category='',
                             doc='',
                             inputs=[  {  'interface': IFloat(min=500, max=1100, step=1.000000),
      'name': 'atmosphericPressure',
      'value': 1000.0},
   {  'interface': IFloat(min=-50, max=60, step=1.000000),
      'name': 'meanTemperature',
      'value': 15.0},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'vapourPressure',
      'value': 10.0},
   {'interface': IBool, 'name': 'prescribeLatentHeat', 'value': 'False'},
   {  'interface': IFloat(min=2, max=3, step=1.000000),
      'name': 'latentHeatPrescribed',
      'value': 2.45},
   {  'interface': IFloat(min=-90, max=90, step=1.000000),
      'name': 'latitude',
      'value': 29.652},
   {'interface': IInt(min=1, max=366, step=1), 'name': 'dayOfYear', 'value': 1},
   {  'interface': IFloat(min=0, max=50, step=1.000000),
      'name': 'globalRadiation',
      'value': 10.0},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'angstromA',
      'value': 0.18},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'angstromB',
      'value': 0.62},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'albedo',
      'value': 0.2},
   {  'interface': IFloat(min=0, max=50, step=1.000000),
      'name': 'windSpeed',
      'value': 2.0}],
                             outputs=[  {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'psychrometricConstant'},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'slopeVapourPressure'},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'saturationDeficit'},
   {  'interface': IFloat(min=0, max=200, step=1.000000),
      'name': 'saturationVapourPressure'},
   {'interface': IFloat(min=2, max=3, step=1.000000), 'name': 'latentHeat'},
   {  'interface': IFloat(min=0, max=60, step=1.000000),
      'name': 'extraterrestrialRadiation'},
   {  'interface': IFloat(min=0, max=0, step=1.000000),
      'name': 'solarDeclination'},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'insolationFraction'},
   {  'interface': IFloat(min=0, max=30, step=1.000000),
      'name': 'netLongwaveRadiation'},
   {  'interface': IFloat(min=-20, max=40, step=1.000000),
      'name': 'netRadiation'},
   {  'interface': IFloat(min=0, max=30, step=1.000000),
      'name': 'referenceEvapotranspiration'}],
                             elt_factory={  2: ('amei.stics.et.penman', 'PsychrometricConstant'),
   3: ('amei.stics.et.penman', 'SlopeSaturationVapourPressure'),
   4: ('amei.stics.et.penman', 'SaturationVapourPressureDeficit'),
   5: ('amei.stics.et.penman', 'LatentHeatOfVaporization'),
   6: ('amei.stics.et.penman', 'ExtraterrestrialRadiation'),
   7: ('amei.stics.et.penman', 'InsolationFraction'),
   8: ('amei.stics.et.penman', 'NetRadiation'),
   9: ('amei.stics.et.penman', 'PenmanReferenceET')},
                             elt_connections={  104563497817320: (2, 0, '__out__', 0),
   104563497817352: (3, 0, '__out__', 1),
   104563497817384: (4, 0, '__out__', 2),
   104563497817416: (4, 1, '__out__', 3),
   104563497817448: (5, 0, '__out__', 4),
   104563497817480: (6, 0, '__out__', 5),
   104563497817512: (6, 1, '__out__', 6),
   104563497817544: (7, 0, '__out__', 7),
   104563497817576: (8, 0, '__out__', 8),
   104563497817608: (8, 1, '__out__', 9),
   104563497817640: (9, 0, '__out__', 10),
   104563497817672: ('__in__', 0, 2, 0),
   104563497817704: ('__in__', 1, 3, 0),
   104563497817736: ('__in__', 1, 4, 0),
   104563497817768: ('__in__', 2, 4, 1),
   104563497817800: ('__in__', 1, 5, 0),
   104563497817832: ('__in__', 3, 5, 1),
   104563497817864: ('__in__', 4, 5, 2),
   104563497817896: ('__in__', 5, 6, 0),
   104563497817928: ('__in__', 6, 6, 1),
   104563497817960: ('__in__', 7, 7, 0),
   104563497817992: ('__in__', 8, 7, 2),
   104563497818024: ('__in__', 9, 7, 3),
   104563497818056: ('__in__', 7, 8, 0),
   104563497818088: ('__in__', 1, 8, 1),
   104563497818120: ('__in__', 2, 8, 2),
   104563497818152: ('__in__', 10, 8, 4),
   104563497818184: ('__in__', 11, 9, 5),
   104563497818216: (2, 0, 9, 3),
   104563497818248: (3, 0, 9, 2),
   104563497818280: (4, 0, 9, 4),
   104563497818312: (5, 0, 9, 1),
   104563497818344: (6, 0, 7, 1),
   104563497818376: (7, 0, 8, 3),
   104563497818408: (8, 1, 9, 0)},
                             elt_data={  2: {  'block': False,
         'caption': 'PsychrometricConstant',
         'delay': 0,
         'hide': True,
         'id': 2,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -102,
         'posy': 100.0,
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
         'posx': -72.58823529411765,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   4: {  'block': False,
         'caption': 'SaturationVapourPressureDeficit',
         'delay': 0,
         'hide': True,
         'id': 4,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -43.176470588235304,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   5: {  'block': False,
         'caption': 'LatentHeatOfVaporization',
         'delay': 0,
         'hide': True,
         'id': 5,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -13.764705882352953,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   6: {  'block': False,
         'caption': 'ExtraterrestrialRadiation',
         'delay': 0,
         'hide': True,
         'id': 6,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 15.647058823529399,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   7: {  'block': False,
         'caption': 'InsolationFraction',
         'delay': 0,
         'hide': True,
         'id': 7,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 45.058823529411754,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   8: {  'block': False,
         'caption': 'NetRadiation',
         'delay': 0,
         'hide': True,
         'id': 8,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 74.4705882352941,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   9: {  'block': False,
         'caption': 'PenmanReferenceET',
         'delay': 0,
         'hide': True,
         'id': 9,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 103.88235294117645,
         'posy': 100.0,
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
                             elt_value={  2: [],
   3: [],
   4: [],
   5: [],
   6: [],
   7: [],
   8: [],
   9: [],
   '__in__': [],
   '__out__': []},
                             elt_ad_hoc={  2: {'position': [-102, 100.0], 'userColor': None, 'useUserColor': True},
   3: {'position': [-72.58823529411765, 100.0], 'userColor': None, 'useUserColor': True},
   4: {'position': [-43.176470588235304, 100.0], 'userColor': None, 'useUserColor': True},
   5: {'position': [-13.764705882352953, 100.0], 'userColor': None, 'useUserColor': True},
   6: {'position': [15.647058823529399, 100.0], 'userColor': None, 'useUserColor': True},
   7: {'position': [45.058823529411754, 100.0], 'userColor': None, 'useUserColor': True},
   8: {'position': [74.4705882352941, 100.0], 'userColor': None, 'useUserColor': True},
   9: {'position': [103.88235294117645, 100.0], 'userColor': None, 'useUserColor': True},
   '__in__': {'position': [250.0, 0], 'userColor': None, 'useUserColor': True},
   '__out__': {'position': [250.0, 500], 'userColor': None, 'useUserColor': True}},
                             lazy=True,
                             eval_algo=None,
                             )





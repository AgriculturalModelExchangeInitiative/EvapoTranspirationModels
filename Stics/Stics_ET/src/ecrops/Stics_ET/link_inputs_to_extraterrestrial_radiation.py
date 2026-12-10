"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToExtraterrestrialRadiation(Step):
    """Map inputs required by ExtraterrestrialRadiation."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'latitude': {'Description': 'latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT', 'Type': 'Number', 'UnitOfMeasure': 'degree', 'StatusVariable': "status.allparameters['latitude']"}, 'dayOfYear': {'Description': 'day of year, 1 to 366; STICS reads it from the simulation date', 'Type': 'Number', 'UnitOfMeasure': 'd', 'StatusVariable': 'status.stics_penman_original.inputs.dayOfYear'}}

    def getoutputslist(self):
        return {'ExtraterrestrialRadiation.latitude': {'Description': 'latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT', 'Type': 'Number', 'UnitOfMeasure': 'degree', 'StatusVariable': "status.allparameters['latitude']"}, 'ExtraterrestrialRadiation.dayOfYear': {'Description': 'day of year, 1 to 366; STICS reads it from the simulation date', 'Type': 'Number', 'UnitOfMeasure': 'd', 'StatusVariable': 'status.extraterrestrial_radiation.inputs.dayOfYear'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'extraterrestrial_radiation'):
            status.extraterrestrial_radiation = Printable()
        model = status.extraterrestrial_radiation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_penman_original'):
            status.stics_penman_original = Printable()
        model = status.stics_penman_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['latitude'] = status.allparameters['latitude']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.extraterrestrial_radiation.inputs.dayOfYear = status.stics_penman_original.inputs.dayOfYear
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.extraterrestrial_radiation.inputs.dayOfYear = status.stics_penman_original.inputs.dayOfYear
        return status

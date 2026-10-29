/** File role: Owner-specific master-data form definitions and field metadata. */
export const ownerMasters = {
  "positions": {
    "path": "/api/hr/masters/positions",
    "owner": "Hr",
    "fields": [
      {
        "key": "departmentId",
        "type": "text",
        "reference": "/api/hr/masters/departments"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "calendars": {
    "path": "/api/hr/masters/calendars",
    "owner": "Hr",
    "fields": [
      {
        "key": "timeZone",
        "type": "text",
        "options": [
          "Asia/Bangkok"
        ],
        "maxLength": 32
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "brands": {
    "path": "/api/crm/masters/brands",
    "owner": "Crm",
    "fields": [],
    "immutableCode": true,
    "companyWide": true
  },
  "bins": {
    "path": "/api/inventory/masters/bins",
    "owner": "Inventory",
    "fields": [
      {
        "key": "warehouseId",
        "type": "text",
        "reference": "/api/inventory/masters/warehouses"
      }
    ],
    "immutableCode": true,
    "companyWide": false
  },
  "contacts": {
    "path": "/api/crm/masters/contacts",
    "owner": "Crm",
    "fields": [
      {
        "key": "customerId",
        "type": "text",
        "reference": "/api/crm/customers"
      },
      {
        "key": "purpose",
        "type": "text",
        "maxLength": 160
      },
      {
        "key": "phone",
        "type": "text",
        "optional": true,
        "maxLength": 32
      },
      {
        "key": "email",
        "type": "text",
        "optional": true,
        "maxLength": 254
      },
      {
        "key": "validFrom",
        "type": "date"
      },
      {
        "key": "validTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "supplierTerms": {
    "path": "/api/purchasing/masters/supplierTerms",
    "owner": "Purchasing",
    "fields": [
      {
        "key": "dueDays",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "3650"
      },
      {
        "key": "currency",
        "type": "text",
        "options": [
          "THB",
          "USD",
          "EUR"
        ],
        "maxLength": 32
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "suppliers": {
    "path": "/api/purchasing/masters/suppliers",
    "owner": "Purchasing",
    "fields": [
      {
        "key": "partyType",
        "type": "text",
        "options": [
          "Individual",
          "Organization"
        ],
        "maxLength": 32
      },
      {
        "key": "contactName",
        "type": "text",
        "optional": true,
        "maxLength": 160
      },
      {
        "key": "phone",
        "type": "text",
        "optional": true,
        "maxLength": 32
      },
      {
        "key": "email",
        "type": "text",
        "optional": true,
        "maxLength": 254
      },
      {
        "key": "address",
        "type": "text",
        "optional": true,
        "maxLength": 500
      },
      {
        "key": "termId",
        "type": "text",
        "reference": "/api/purchasing/masters/supplierTerms"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "calendarDays": {
    "path": "/api/hr/masters/calendarDays",
    "owner": "Hr",
    "fields": [
      {
        "key": "calendarId",
        "type": "text",
        "reference": "/api/hr/masters/calendars"
      },
      {
        "key": "day",
        "type": "date"
      },
      {
        "key": "dayKind",
        "type": "text",
        "options": [
          "Working",
          "Holiday"
        ],
        "maxLength": 32
      },
      {
        "key": "reason",
        "type": "text",
        "maxLength": 500
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "conversions": {
    "path": "/api/inventory/masters/conversions",
    "owner": "Inventory",
    "fields": [
      {
        "key": "itemId",
        "type": "text",
        "reference": "/api/inventory/masters/items"
      },
      {
        "key": "fromUnitId",
        "type": "text",
        "reference": "/api/inventory/masters/units"
      },
      {
        "key": "baseUnitId",
        "type": "text",
        "reference": "/api/inventory/masters/units"
      },
      {
        "key": "factor",
        "type": "number",
        "step": "0.0001",
        "max": "99999999999999.9999"
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "departments": {
    "path": "/api/hr/masters/departments",
    "owner": "Hr",
    "fields": [],
    "immutableCode": true,
    "companyWide": true
  },
  "content": {
    "path": "/api/cms/masters/content",
    "owner": "Cms",
    "fields": [
      {
        "key": "contentKind",
        "type": "text",
        "options": [
          "Shop",
          "Banner",
          "Service"
        ],
        "maxLength": 32
      },
      {
        "key": "body",
        "type": "text",
        "maxLength": 4000
      },
      {
        "key": "imageUrl",
        "type": "text",
        "optional": true,
        "maxLength": 500
      },
      {
        "key": "linkUrl",
        "type": "text",
        "optional": true,
        "maxLength": 500
      },
      {
        "key": "displayOrder",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "10000"
      },
      {
        "key": "channel",
        "type": "text",
        "options": [
          "Website",
          "Display"
        ],
        "maxLength": 32
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "units": {
    "path": "/api/inventory/masters/units",
    "owner": "Inventory",
    "fields": [
      {
        "key": "decimalPlaces",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "4"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "promotions": {
    "path": "/api/cms/masters/promotions",
    "owner": "Cms",
    "fields": [
      {
        "key": "promotionType",
        "type": "text",
        "options": [
          "Publicity",
          "Amount",
          "Percent",
          "SpecialPrice"
        ],
        "maxLength": 32
      },
      {
        "key": "value",
        "type": "number",
        "step": "0.0001",
        "max": "99999999999999.9999"
      },
      {
        "key": "minimumSpend",
        "type": "number",
        "step": "0.0001",
        "max": "99999999999999.9999"
      },
      {
        "key": "discountCap",
        "type": "number",
        "step": "0.0001",
        "max": "99999999999999.9999"
      },
      {
        "key": "totalQuota",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "1000000"
      },
      {
        "key": "memberQuota",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "1000000"
      },
      {
        "key": "channel",
        "type": "text",
        "options": [
          "Website",
          "Display",
          "POS"
        ],
        "maxLength": 32
      },
      {
        "key": "eligibleKind",
        "type": "text",
        "options": [
          "Bill",
          "Item",
          "Service"
        ],
        "maxLength": 32
      },
      {
        "key": "itemId",
        "type": "text",
        "reference": "/api/inventory/masters/items",
        "optional": true
      },
      {
        "key": "serviceId",
        "type": "text",
        "reference": "/api/service/catalog",
        "optional": true
      },
      {
        "key": "effectiveFrom",
        "type": "datetime-local"
      },
      {
        "key": "effectiveTo",
        "type": "datetime-local"
      },
      {
        "key": "body",
        "type": "text",
        "maxLength": 2000
      }
    ],
    "immutableCode": true,
    "companyWide": false
  },
  "shifts": {
    "path": "/api/hr/masters/shifts",
    "owner": "Hr",
    "fields": [
      {
        "key": "calendarId",
        "type": "text",
        "reference": "/api/hr/masters/calendars"
      },
      {
        "key": "startTime",
        "type": "text",
        "maxLength": 5
      },
      {
        "key": "endTime",
        "type": "text",
        "maxLength": 5
      },
      {
        "key": "breakMinutes",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "1439"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "skills": {
    "path": "/api/hr/masters/skills",
    "owner": "Hr",
    "fields": [
      {
        "key": "description",
        "type": "text",
        "optional": true,
        "maxLength": 500
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "accountMappings": {
    "path": "/api/accounting/masters/accountMappings",
    "owner": "Accounting",
    "fields": [
      {
        "key": "sourceEvent",
        "type": "text",
        "options": [
          "ServiceSale",
          "PartSale",
          "PaymentReceipt",
          "SupplierInvoice",
          "InventoryCost"
        ],
        "maxLength": 32
      },
      {
        "key": "debitAccountId",
        "type": "text",
        "reference": "/api/accounting/accounts"
      },
      {
        "key": "creditAccountId",
        "type": "text",
        "reference": "/api/accounting/accounts"
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "vehicleModels": {
    "path": "/api/crm/masters/vehicleModels",
    "owner": "Crm",
    "fields": [
      {
        "key": "brandId",
        "type": "text",
        "reference": "/api/crm/masters/brands"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "items": {
    "path": "/api/inventory/masters/items",
    "owner": "Inventory",
    "fields": [
      {
        "key": "baseUnitId",
        "type": "text",
        "reference": "/api/inventory/masters/units"
      },
      {
        "key": "quantityScale",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "4"
      },
      {
        "key": "trackingMode",
        "type": "text",
        "options": [
          "None",
          "Lot",
          "Serial"
        ],
        "maxLength": 32
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "warehouses": {
    "path": "/api/inventory/masters/warehouses",
    "owner": "Inventory",
    "fields": [
      {
        "key": "location",
        "type": "text",
        "maxLength": 300
      }
    ],
    "immutableCode": true,
    "companyWide": false
  },
  "otRules": {
    "path": "/api/hr/masters/otRules",
    "owner": "Hr",
    "fields": [
      {
        "key": "basis",
        "type": "text",
        "options": [
          "HourlyRate"
        ],
        "maxLength": 32
      },
      {
        "key": "multiplier",
        "type": "number",
        "step": "0.0001",
        "max": "100"
      },
      {
        "key": "roundingMinutes",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "60"
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "compensationRules": {
    "path": "/api/hr/masters/compensationRules",
    "owner": "Hr",
    "fields": [
      {
        "key": "kind",
        "type": "text",
        "options": [
          "Earning",
          "Deduction"
        ],
        "maxLength": 32
      },
      {
        "key": "calculation",
        "type": "text",
        "options": [
          "FixedAmount",
          "PerHour",
          "Percent"
        ],
        "maxLength": 32
      },
      {
        "key": "rate",
        "type": "number",
        "step": "0.0001",
        "max": "99999999999999.9999"
      },
      {
        "key": "currency",
        "type": "text",
        "options": [
          "THB",
          "USD",
          "EUR"
        ],
        "maxLength": 32
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "leaveTypes": {
    "path": "/api/hr/masters/leaveTypes",
    "owner": "Hr",
    "fields": [
      {
        "key": "unit",
        "type": "text",
        "options": [
          "Day",
          "Hour"
        ],
        "maxLength": 32
      },
      {
        "key": "entitlement",
        "type": "number",
        "step": "0.0001",
        "max": "9999"
      },
      {
        "key": "payTreatment",
        "type": "text",
        "options": [
          "Paid",
          "Unpaid",
          "Pending"
        ],
        "maxLength": 32
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "paymentChannels": {
    "path": "/api/billing/masters/paymentChannels",
    "owner": "Billing",
    "fields": [
      {
        "key": "channelType",
        "type": "text",
        "options": [
          "Cash",
          "Transfer",
          "Card"
        ],
        "maxLength": 32
      },
      {
        "key": "verification",
        "type": "text",
        "options": [
          "ManualReview",
          "ProviderVerification"
        ],
        "maxLength": 32
      },
      {
        "key": "providerReference",
        "type": "text",
        "optional": true,
        "maxLength": 160
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "periods": {
    "path": "/api/accounting/masters/periods",
    "owner": "Accounting",
    "fields": [
      {
        "key": "startDate",
        "type": "date"
      },
      {
        "key": "endDate",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  },
  "tiers": {
    "path": "/api/loyalty/masters/tiers",
    "owner": "Loyalty",
    "fields": [
      {
        "key": "qualification",
        "type": "text",
        "options": [
          "Spend",
          "Points",
          "Visits"
        ],
        "maxLength": 32
      },
      {
        "key": "threshold",
        "type": "number",
        "step": "0.0001",
        "max": "99999999999999.9999"
      },
      {
        "key": "windowDays",
        "type": "number",
        "integer": true,
        "step": "1",
        "max": "3650"
      },
      {
        "key": "benefits",
        "type": "text",
        "maxLength": 500
      },
      {
        "key": "effectiveFrom",
        "type": "date"
      },
      {
        "key": "effectiveTo",
        "type": "date"
      }
    ],
    "immutableCode": true,
    "companyWide": true
  }
};
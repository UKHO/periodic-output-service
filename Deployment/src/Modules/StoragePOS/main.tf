resource "azurerm_storage_account" "pos_storage" {
  name                              = var.storage_account_pos_name
  resource_group_name               = var.resource_group_name
  location                          = var.location
  account_tier                      = "Standard"
  account_replication_type          = "LRS"
  account_kind                      = "StorageV2"
  
  tags                              = var.tags
}

resource "azurerm_storage_table" "aio_config_table" {
  name                  = var.aio_config_table_name
  storage_account_name  = azurerm_storage_account.pos_storage.name
}

resource "azurerm_storage_account_network_rules" "pos_storage_rules" {
  storage_account_id         = azurerm_storage_account.pos_storage.id
  default_action             = "Deny"
  ip_rules                   = var.allowed_ips
  bypass                     = ["Logging", "Metrics", "AzureServices"]
  virtual_network_subnet_ids = [var.m_spoke_subnet, var.agent_2204_subnet, var.agent_prd_subnet]

  depends_on = [
    azurerm_storage_table.aio_config_table
  ]
}

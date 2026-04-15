-- Tablas base
create table if not exists products (
    id uuid primary key default gen_random_uuid(),
    name text not null,
    price numeric(10,2) not null,
    is_available boolean not null default true
);

create table if not exists dining_tables (
    number int primary key,
    is_active boolean not null default true,
    is_occupied boolean not null default false
);

create table if not exists orders (
    id uuid primary key default gen_random_uuid(),
    table_number int not null references dining_tables(number),
    total numeric(10,2) not null,
    status text not null,
    created_at_utc timestamptz not null default now()
);

create table if not exists order_items (
    order_id uuid not null references orders(id),
    product_id uuid not null references products(id),
    quantity int not null,
    unit_price numeric(10,2) not null
);

create or replace function sp_get_products()
returns table(id uuid, name text, price numeric, is_available boolean)
language sql
as $$
    select p.id, p.name, p.price, p.is_available from products p order by p.name;
$$;

create or replace function sp_create_product(p_name text, p_price numeric, p_is_available boolean)
returns table(id uuid, name text, price numeric, is_available boolean)
language sql
as $$
    insert into products(name, price, is_available)
    values (p_name, p_price, p_is_available)
    returning products.id, products.name, products.price, products.is_available;
$$;

create or replace function sp_update_product(p_id uuid, p_name text, p_price numeric, p_is_available boolean)
returns table(id uuid, name text, price numeric, is_available boolean)
language sql
as $$
    update products
    set name = p_name, price = p_price, is_available = p_is_available
    where products.id = p_id
    returning products.id, products.name, products.price, products.is_available;
$$;

create or replace function sp_delete_product(p_id uuid)
returns void
language sql
as $$
    delete from products where products.id = p_id;
$$;

create or replace function sp_get_table(p_table_number int)
returns table(number int, is_active boolean, is_occupied boolean)
language sql
as $$
    select t.number, t.is_active, t.is_occupied
    from dining_tables t
    where t.number = p_table_number;
$$;

create or replace function sp_get_products_by_ids(p_ids_json jsonb)
returns table(id uuid, name text, price numeric, is_available boolean)
language sql
as $$
    select p.id, p.name, p.price, p.is_available
    from products p
    join jsonb_array_elements_text(p_ids_json) arr(id_txt) on p.id = arr.id_txt::uuid;
$$;

create or replace function sp_create_order(p_table_number int, p_total numeric, p_items_json jsonb)
returns uuid
language plpgsql
as $$
declare
    new_order_id uuid;
begin
    insert into orders(table_number, total, status)
    values (p_table_number, p_total, 'RECIBIDO')
    returning id into new_order_id;

    insert into order_items(order_id, product_id, quantity, unit_price)
    select
        new_order_id,
        (x->>'product_id')::uuid,
        (x->>'quantity')::int,
        (x->>'unit_price')::numeric
    from jsonb_array_elements(p_items_json) x;

    return new_order_id;
end;
$$;

create or replace function sp_set_table_occupied(p_table_number int)
returns void
language sql
as $$
    update dining_tables
    set is_occupied = true
    where number = p_table_number;
$$;
